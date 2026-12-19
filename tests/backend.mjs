// Run from the project root after a Release build. LocalDB demo only.
import { spawn } from 'node:child_process';
import { createServer } from 'node:http';
import { randomUUID } from 'node:crypto';
import assert from 'node:assert/strict';
import { setTimeout as delay } from 'node:timers/promises';

const account = () => ({ firstName:'API', lastName:'Test', email:randomUUID()+'@example.invalid', password:'Test!'+randomUUID() });
const admin = account();
let received;
const mock = createServer(async (req, res) => {
  let body = '';
  for await (const chunk of req) body += chunk;
  received = JSON.parse(body);
  res.setHeader('Content-Type', 'application/json');
  res.end(JSON.stringify(req.url === '/embeddings' ? {data:[{embedding:[1,0]}]} :
    {choices:[{message:{content:'Test cevabı'}}]}));
});
await new Promise(resolve => mock.listen(0,'127.0.0.1',resolve));
const root = 'http://127.0.0.1:5197';
async function call(path, token, body, status=200, method=body?'POST':'GET') {
  const res = await fetch(root+'/api/'+path, {method, headers:{
    'Content-Type':'application/json', ...(token ? {Authorization:'Bearer '+token} : {})
  }, body:JSON.stringify(body)});
  assert.equal(res.status,status,path+' HTTP '+res.status);
  if (status===200 && method!=='DELETE') return res.json();
}

async function test(online) {
  const server = spawn('dotnet',['bin/Release/net9.0/ChatBotApi.dll'],{
    windowsHide:true, stdio:'inherit', env:{...process.env, ASPNETCORE_ENVIRONMENT:'Development',
      ASPNETCORE_URLS:root, DOTNET_ROLL_FORWARD:'Major', LocalDemo:'true', DemoTests:'true',
      Qdrant__Enabled:'false', AiApi__BaseUrl:online?'http://127.0.0.1:'+mock.address().port:'',
      AiApi__ApiKey:online?'mock':'', AiApi__EmbeddingModel:'mock',
      SeedAdmin__Email:admin.email, SeedAdmin__Password:admin.password}
  });
  const exit = new Promise(resolve => server.once('exit',resolve));
  let token;
  const ids = [];
  try {
    for (let i=0;i<80;i++) {
      if (server.exitCode!==null) throw Error('Server failed to start');
      try { await fetch(root+'/api/ai/status'); break; } catch { await delay(250); }
    }
    await call('ai/status',null,undefined,401);
    const login = await call('auth/login',null,admin);
    token = login.token;
    ids.push(login.id);
    const user = account();
    const registered = await call('auth/register',null,user);
    ids.unshift(registered.id);
    const u = (await call('auth/login',null,user)).token;
    assert.equal((await call('user/me',u)).role,'User');
    assert.equal(login.role,'Admin');
    await call('user/logs',null,undefined,401);
    await call('user/logs',u,undefined,403);
    await call('user/users',u,undefined,403);
    const sample = account();
    await call('user/users',u,sample,403);
    const added = await call('user/users',token,sample);
    ids.unshift(added.id);
    const old = (await call('auth/login',null,sample)).token;
    const path = 'user/users/'+added.id;
    await call(path,u,sample,403,'PUT');
    await call(path,u,undefined,403,'DELETE');
    await call(path,token,{...sample,firstName:'Updated'},200,'PUT');
    const list = await call('user/users',token);
    assert.equal(list.find(x=>x.id===added.id).firstName,'Updated');
    assert.equal(list.find(x=>x.id===login.id).role,'Admin');
    await call(path,token,undefined,200,'DELETE');
    ids.shift();
    await call('user/me',old,undefined,401);
    const events = await call('user/logs',token);
    assert.ok(events.some(e=>e.method==='DELETE' && e.target===added.id && e.status===200 && Number(e.userId)===login.id));
    for (const secret of [sample.password, sample.email, token]) assert.ok(!JSON.stringify(events).includes(secret));
    console.log('Admin CRUD and log checks passed');
    assert.equal((await call('ai/status',u)).aiConfigured,online);
    await call('qdrant/status',u,undefined,403);
    assert.equal((await call('qdrant/status',token)).enabled,false);
    await call('qdrant/index',token,{},503);
    await call('ai/embedding',u,{text:'test'},403);
    await call('ai/ask',u,{category:9,message:'test'},400);
    const ask = {category:2,message:'Şifremi nasıl yenilerim?'};
    const questions = await call('chat/suggestions/2',u);
    assert.equal(questions.length,3);
    assert.deepEqual(await call('chat/suggestions/1',u),[]);
    if (!online) {
      assert.equal((await call('ai/ask',u,{category:2,message:'  ŞİFREMİ NASIL YENİLERİM?  '})).mode,'faq');
      assert.equal((await call('ai/ask',u,{category:2,message:'Bilinmeyen soru'})).mode,'offline');
    }
    await call('chat/suggestions/9',u,undefined,400);
    for (const message of questions) {
      const result = await call('ai/ask',u,{category:2,message});
      assert.equal(result.sources[0].question,message);
      assert.equal(result.mode,online?'ai':'faq');
    }
    const reply = await call('ai/ask',u,ask);
    assert.equal(reply.mode,online?'ai':'faq');
    assert.equal((await call('chat/history',u)).length,0);
    const {id} = await call('chat/history',u,{category:2});
    await call('chat/message/'+id,token,undefined,404);
    const msg = {chatHistoryId:id,message:ask.message};
    const live = await call('chat/message',u,msg);
    const saved = (await call('chat/message/'+id,u))[1];
    assert.equal(saved.mode,live.mode);
    assert.deepEqual(saved.sources,live.sources);
    assert.equal(saved.sources[0].question,ask.message);
    assert.deepEqual((await call('chat/message/'+id,u)).map(x=>x.senderType),[1,2]);
    if (online) {
      await call('chat/message',u,{...msg,message:'İkinci soru'});
      assert.deepEqual(received.messages.map(x=>x.role),['system','user','assistant','user']);
      for(let i=3;i<=7;i++) await call('chat/message',u,{...msg,message:'Q'+i});
      assert.equal(received.messages.length,12);
      assert.equal(received.messages.at(-1).content,'Q7');
      assert.equal((await call('ai/embedding',token,{text:'test'})).dimensions,2);
    }
    console.log(online?'Mock AI and embedding passed':'Offline FAQ passed');
  } finally {
    try {
      for (const id of ids) await call('user/users/'+id,token,undefined,200,'DELETE');
    } finally { server.kill(); await exit; }
  }
}
try { await test(false); await test(true); } finally { mock.close(); }
