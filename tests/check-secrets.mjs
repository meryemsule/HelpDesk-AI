import {execFileSync} from 'node:child_process';
const git = (...args) => execFileSync('git',args,{encoding:'utf8',maxBuffer:8e6});
const paths=git('ls-files','-z').split('\0').filter(Boolean);
const bad=new Set();
for(const p of paths){
 const data=git('show',':'+p);
 if(/(^|\/)(\.env|\.vs\/|node_modules\/|dist\/|bin\/|obj\/)|\.(zip|pfx|pem|key|user|db|mdf|ldf|bak|log)$/i.test(p))bad.add(p);
 if(/-----BEGIN [A-Z ]*PRIVATE KEY-----|gh[pousr]_[a-zA-Z0-9]{30,}|github_pat_[a-zA-Z0-9_]{30,}|sk-[a-zA-Z0-9_-]{20,}|AKIA[A-Z0-9]{16}|eyJ[\w-]{18,}\.[\w-]+\.[\w-]+|https?:\/\/[^/\s:@]+:[^/\s@]+@|[A-Z]:\\Users\\/i.test(data))bad.add(p);
 if(/(?<![\w/])"?(?:password|apikey|api_key|access_token|secret|signingkey)"?\s*[:=]\s*["'][^"'\r\n]{6,}["']/i.test(data))bad.add(p);
 if(/^appsettings.*json$/.test(p)){
  const check=o=>Object.entries(o).forEach(([k,v])=>{if(v && typeof v==='object')check(v);else if(v&&/^(Key|ApiKey|Password|Username|From|Url|BaseUrl|DefaultConnection|HelpDeskConnection)$/i.test(k))bad.add(p)});
  check(JSON.parse(data.replace(/^\uFEFF/,'')));
 }
}
if(bad.size){console.error('Review staged files:',[...bad]);process.exit(1)}
console.log(paths.length+' staged files checked.');

