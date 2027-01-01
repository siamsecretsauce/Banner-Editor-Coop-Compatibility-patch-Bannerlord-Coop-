// Development tests. Paths point at the workspace they were written in; game and Coop DLLs are not included.
using System;using System.IO;using System.Linq;using System.Reflection;using System.Runtime.Loader;
static class Boot{
 static readonly string[] Dirs={"/home/claude/bannerfix/tests/ui/SandBox.View/bin/Debug/net10.0","/home/claude/bannerfix/tests/ui/SandBox.GauntletUI/bin/Debug/net10.0","/home/claude/audit_src/cct/src/CoodszHost/DedicatedServerRepair/engine/bin/Win64_Shipping_Server","/home/claude/game_ref/sb","/home/claude/bannerfix_ref/x/CoOp/bin/Win64_Shipping_Client","/home/claude/game_ref/tw"};
 static int Main(string[] a){
  Environment.SetEnvironmentVariable("COOP_DISABLE_SEQ","1");
  AssemblyLoadContext.Default.Resolving+=(c,n)=>{foreach(var d in Dirs){var p=Path.Combine(d,n.Name+".dll");if(File.Exists(p))return c.LoadFromAssemblyPath(p);}return null;};
  return Tests.Run(a);
 }}
