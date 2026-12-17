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
      ASPNETCORE_URLS:root, DOTNET_ROLL_FORWARD:'Major', LocalDemo:'true',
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
    assert.equal((await call('ai/status',u)).aiConfigured,online);
    await call('qdrant/status',u,undefined,403);
    assert.equal((await call('qdrant/status',token)).enabled,false);
    await call('qdrant/index',token,{},503);
    await call('ai/embedding',u,{text:'test'},403);
    await call('ai/ask',u,{category:9,message:'test'},400);
    const ask = {category:2,message:'Şifremi nasıl yenilerim?'};
    const reply = await call('ai/ask',u,ask);
    assert.equal(reply.mode,online?'ai':'faq');
    assert.equal((await call('chat/history',u)).length,0);
    const {id} = await call('chat/history',u,{category:2});
    await call('chat/message/'+id,token,undefined,404);
    const msg = {chatHistoryId:id,message:ask.message};
    await call('chat/message',u,msg);
    assert.deepEqual((await call('chat/message/'+id,u)).map(x=>x.senderType),[1,2]);
    if (online) {
      await call('chat/message',u,{...msg,message:'İkinci soru'});
      assert.deepEqual(received.messages.map(x=>x.role),['system','user','assistant','user']);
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
