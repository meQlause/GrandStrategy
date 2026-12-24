#!/bin/bash
# build_mono.sh <libdir> <outdir>
set -e; L=$1; O=$2; cd ~/work/bench; mkdir -p $O; cp $L/GS.*.dll $O/
A=/usr/lib/mono/4.8-api
dotnet /usr/lib/dotnet/sdk/8.0.134/Roslyn/bincore/csc.dll -nologo -noconfig -nostdlib+ -optimize+ -langversion:latest -nowarn:CS1701,CS1702,CS8632 $(grep -q StopWhen $L/GS.Sim.dll && echo -d:RT) -t:exe -out:$O/RtBench.exe -r:$A/mscorlib.dll -r:$A/System.dll -r:$A/System.Core.dll -r:$A/Facades/netstandard.dll -r:$A/Facades/System.Runtime.dll $(for x in $L/GS.*.dll; do echo -r:$x; done) src/*.cs
[ -f nj/Newtonsoft.Json.dll ] && cp nj/Newtonsoft.Json.dll $O/ || cp $L/Newtonsoft.Json.dll $O/
