#!/bin/bash
# nunit.sh <tree>: real NUnit, 4 processes at once (build first)
cd $1; L=/tmp/nu_$(basename $1); rm -rf $L; mkdir -p $L
S=tests/Sim.Tests/bin/Release/net8.0/GS.Tests.Sim.dll; O=$(ls tests/*/bin/Release/net8.0/GS.Tests.*.dll | awk -F/ '{n=$2; sub(/\.Tests$/,"",n); if($NF=="GS.Tests." n ".dll" && n!="Sim" && n!="Console")print}')
A='FullyQualifiedName~.Sim.SimulationTests.'; B='FullyQualifiedName~.ActorSimulationTests.'; C='FullyQualifiedName~.ActorEventTests.'
R='FullyQualifiedName!~.Sim.SimulationTests.&FullyQualifiedName!~.ActorSimulationTests.&FullyQualifiedName!~.ActorEventTests.'
t(){ n=$1; shift; dotnet test "$@" --nologo > $L/$n.txt 2>&1; echo "exit $?" >> $L/$n.txt; }
t a $S --filter "$A" & t b $S --filter "$B" & (t c $S --filter "$C"; t d tests/Console.Tests/bin/Release/net8.0/GS.Tests.Console.dll) & (t e $O; t f $S --filter "$R") & wait
grep -hE 'Passed!|Failed!|^ +Failed |Skipped |^exit|error' $L/*.txt; echo DONE
