from sys import argv
from json import dump

if len(argv) < 2:
    print("missing argument")
    exit()

try:
    with open(argv[1]) as r: data = [line.split("\t") for line in r.read().splitlines()]
except:
    print(f"error opening file {argv[1]}")
    exit()

byTier = [[] for _ in range(25)]

for task in data:
    tier = int(task[0])
    name = task[2]
    tags = [s for s in task[3:] if s]
    byTier[tier - 1].append({"name": name, "types": tags})

# who needs a json module?
with open("ITJBingo_SRL.json", "w") as w: dump(byTier, w, indent=2)
