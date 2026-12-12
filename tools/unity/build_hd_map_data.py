import argparse
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))

from hd_map.config import DEFAULT_OUT  # noqa: E402
from hd_map.pipeline import run_levels  # noqa: E402


def main():
    parser = argparse.ArgumentParser(description="Offline HD map data tile pyramid (D-153 slice 2a)")
    parser.add_argument("--out", default=str(DEFAULT_OUT), help="output directory (outside the repo)")
    parser.add_argument("--max-level", type=int, default=3)
    parser.add_argument("--min-level", type=int, default=0)
    parser.add_argument("--workers", type=int, default=5)
    parser.add_argument("--force", action="store_true", help="rebuild tiles that already exist")
    parser.add_argument("--limit", type=int, default=None, help="debug: only the first N tiles of each level")
    args = parser.parse_args()
    levels = list(range(args.min_level, args.max_level + 1))
    run_levels(args.out, levels, args.workers, args.force, args.limit)


if __name__ == "__main__":
    main()
