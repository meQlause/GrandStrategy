#!/bin/bash
# clip.sh out crop name|label|x|y ...
F=$(fc-list | grep -i "DejaVuSans-Bold.ttf" | head -1 | cut -d: -f1); out=$1; shift; i=0; l=/tmp/out/list_$out.txt; : > $l
for a in "$@"; do IFS='|' read n t x y <<< "$a"; ffmpeg -y -loglevel error -framerate 12 -i /tmp/out/${n}_%03d.png -vf "crop=1120:630:(iw-1120)/2+${x:-0}:(ih-630)/2+${y:-0},scale=1280:720:flags=lanczos,drawbox=y=ih-64:h=64:color=black@0.55:t=fill,drawtext=fontfile=$F:text='$t':fontcolor=white:fontsize=30:x=24:y=h-46" -c:v libx264 -crf 20 -pix_fmt yuv420p /tmp/out/p_$n.mp4; echo "file p_$n.mp4" >> $l; done
ffmpeg -y -loglevel error -f concat -safe 0 -i $l -c copy -movflags +faststart /tmp/out/$out.mp4; ls -la /tmp/out/$out.mp4
