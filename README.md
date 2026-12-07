# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
One technical problem that I accidently overlooked was when I noticed that UI for the checklist wasn't showing up and I was given an error (ArgumentException: The Object you want to instantiate is null.) I've checked to code to see if there were any errors but the code said there were no issue found. Still, I searched around to see if I miss anything that caused this error. I was looking through HUD class until I saw  [SerializeField] private ChecklistItemUI _checklistItemPrefab; in which I realized that I completely forgot to create a prefab for the UI with the required game objects. So, I created a prefab called "CheckListItem", and gave it the CheckListItem script. Then added two children game objects to it, one containing the image for the checklist box and the other with the food items so I can move them around. After, I added the prefab into Hub script in the HUD gameobject. Finally, I pressed play and the error was no longer there and I could finally see the checklist.

### Milestone 2
One technical problem that occurred when I was coding was when I kept getting an error that said "There is no argument given that corresponds to the required parameter 'rarity' of 'GameController.Kicked(GameObject, Kickable.Itemrarity)" even though I thought I set the parameters right in the switch statement. So, I double clicked on the error and it took me to the Kick() method in the Kickable class. That's when I realized that the gamecontroller class had no way of knowing what rarity the gameobject my player just kicked had. So, I created  [SerializeField] private Itemrarity _rarity; at the top of this class so I can toggle what rarity a game object should have. Then, in the Kick method, I rewrote _gameController.Kicked(gameObject); to  _gameController.Kicked(gameObject, _rarity); so the gamecontroller can know what type of rarity a gameobject could be.

## Playtesting Reports
### Milestone 1
#### Report 1
1. To: chezz_

It seems everything works fine, the there are four animations states, the checklists checks off the required items, and I can't double jump. However, one thing I noticed is that the moment I kick an object, it disappears. Instead, it should be moved by the force of the kick instead of just being deleted.

#### Report 2
2. To: Brennan Roylo

When playing the game, I didn't see any bugs or any of the sort. However, I did noticed the timer on the top right flickers into it's position the moment I press start.

### Milestone 2
#### Report 1
1. To: dylan l

The game follows everything in the rubric. The only problems that I have noticed is that the points are increasing by 2 for every rarity and that I jump again if jump up towards a platform directly below.

#### Report 2
2. To: Muphone.

I've noticed that sometimes I get stuck on the bottom area as if there is an invisible wall. However, by going towards the other direction and back it goes away. Other than that, everything else works

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
