cd ~/work/aset; for g in "$@"; do NOB=1 bash go.sh $g.jobs.json $g.json > /tmp/$g.log 2>&1; done
