#!/bin/bash
cd /root/work/preview; W=$1; H=$2; M=$3; shift 3
printf '%s\n' "$@" | xargs -P 2 -I{} sh -c 'dotnet host/bin/Release/net8.0/host.dll '"$W $H ${PLAYER:-idn} $M"' {} > {}.log 2>&1'
for f in "$@"; do grep -v "no shader" $f.log | tail -${TAIL:-12}; done
