# Produce a compression dictionary, not a replay tape.
import re, sys
for line in sys.stdin.buffer:
    def shifted(m):
        n = int(m.group(1))
        return b'"n":' + str(n + 9 if n >= 2468 else n).encode()
    sys.stdout.buffer.write(re.sub(rb'"n":(\d+)', shifted, line, count=1))
