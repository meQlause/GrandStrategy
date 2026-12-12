#!/bin/sh
ssh -T -i ~/.ssh/render_laptop -o BatchMode=yes -o ConnectTimeout=10 ardial@192.168.1.4 "powershell -NoProfile -Command \"Get-Process blender,msedge,msedgewebview2 -ErrorAction SilentlyContinue | Stop-Process -Force\""
