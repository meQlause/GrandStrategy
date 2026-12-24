#!/bin/bash
# crop.sh out.jpg WxH+X+Y a b c d
o=$1; g=$2; shift 2; cd /tmp/out; l=(); for f in "$@"; do convert $f.png -gravity center -crop $g +repage /tmp/out/k_$f.png; l+=(k_$f.png); done; montage "${l[@]}" -tile 2x -geometry +4+4 $o
