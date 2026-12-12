#!/bin/sh
K="-i $HOME/.ssh/render_laptop -o BatchMode=yes -o ConnectTimeout=10"
for job in "$@"; do
  name="${job%%:*}"; mode="${job##*:}"
  while true; do
    free=$(ssh -T $K ardial@192.168.1.4 "powershell -NoProfile -Command \"[int]((Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory/1024)\"" 2>/dev/null | tr -d '\r')
    [ -n "$free" ] && [ "$free" -ge 4000 ] && break
    sleep 20
  done
  (sh run_events.sh $name 1.0 $mode > /tmp/q_$name.log 2>&1 &)
  sleep 45
done
