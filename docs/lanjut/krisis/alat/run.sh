#!/bin/bash
# run.sh <build> <data dir> <tag> <years> <seeds...>
B=$1; D=$2; T=$3; Y=$4; shift 4
for s in "$@"; do DOTNET_gcServer=0 DOTNET_PROCESSOR_COUNT=2 nohup dotnet ~/work/out/$B/GS.Tests.Sim.dll $D $s $Y ~/work/runs/${T}_$s > ~/work/runs/${T}_$s.err 2>&1 & done; wait
