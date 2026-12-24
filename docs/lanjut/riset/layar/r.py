from real import *
import sys
b='/root/work/runs/L1.board.idn.%s.json'
R=os.path.expanduser('~/work/mock/')
screen('r1.png',b%sys.argv[1],br=sys.argv[2],pick=sys.argv[3] if len(sys.argv)>3 else None,at='kini',frac=.4)
screen('r2.png',b%sys.argv[1],mode='semua')
