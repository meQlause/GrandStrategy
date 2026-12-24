#!/bin/bash
# build_bench.sh <libdir> [src files...]
set -e; L=$1; cd ~/work/bench
NET=$(ls -d /usr/lib/dotnet/packs/Microsoft.NETCore.App.Ref/*/ref/net8.0)
dotnet /usr/lib/dotnet/sdk/8.0.134/Roslyn/bincore/csc.dll -nologo -noconfig -nostdlib+ -optimize+ -debug:portable -langversion:latest -nowarn:CS1701,CS1702 -d:NET $(grep -q StopWhen $L/GS.Sim.dll && echo -d:RT) -t:exe -out:$L/RtBench.dll $(for x in $NET/*.dll; do echo -r:$x; done) $(for x in $L/GS.*.dll; do echo -r:$x; done) src/*.cs
V=$(ls /usr/lib/dotnet/shared/Microsoft.NETCore.App | tail -1)
echo "{\"runtimeOptions\":{\"tfm\":\"net8.0\",\"framework\":{\"name\":\"Microsoft.NETCore.App\",\"version\":\"$V\"},\"configProperties\":{\"System.GC.Concurrent\":true,\"System.GC.Server\":false}}}" > $L/RtBench.runtimeconfig.json
