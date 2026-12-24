# Constellation Monster: UI design brief

Paste this as written. Asking for every screen at once usually lowers quality, so send "Shared brief" first, then request one or two screens at a time.

---

## Shared brief (send this first)

Please design UI screen mockups for a PC game called "별자리 몬스터" (Constellation Monster, working title).

### About the game
- The player photographs stars in the night sky, then connects the captured stars with lines to make a constellation.
- A "star fairy" carrying that constellation is born. Fairies fight automatically on a 3D battlefield seen from a quarter view.
- During battle the player only taps skill cards. The combat works like Blue Archive.
- The mood is cute and cozy.
- It is a PC game made in Unity and played with a mouse.

### Style: constellation field guide, old star chart
- It should feel like an old star chart or a field guide lying open.
- Use panels with a faded paper texture, thin gold lines, and star chart ornaments such as tick marks and compass roses.
- Draw constellations with gold lines and star shapes.
- It must not feel serious or heavy. Make it round and cute, like a picture guide made for children.
- Use a round, easy to read Korean typeface.

### Role colors
| Role | Weapon | Color |
| --- | --- | --- |
| Tank (탱커) | Star shield | Sky blue |
| Ranged (원거리) | Meteor bow | Yellow |
| Healer (회복) | Crescent staff | Mint |

### Currencies
- Coin (코인): a gold coin
- Gem (보석): a mint gem
- Film (필름): a roll of camera film

### Requirements
- Every screen is 16:9 landscape (1920 x 1080).
- All text on screen is in Korean. Use the Korean labels given in quotes below.
- Include every button and piece of information listed. Do not add features that are not listed.
- Keep colors, typeface, button shapes and panel shapes consistent so every screen looks like the same game.
- On the battle screen and the star photo screen the 3D background is the main subject. Keep the UI small and at the edges so it does not cover the background.

### Avoid
- An app dashboard look: a dark navy background filled with rounded rectangle panels
- Purple gradients, neon, glow effects
- Every button being the same pill shape
- Emoji on buttons or titles
- English text on screen

---

## Screen requests (send one at a time)

### 1. Title screen
- Game title "별자리 몬스터"
- Three buttons: "게임 시작" (Start game), "옵션" (Options), "나가기" (Quit)
- Background: a night sky with one large constellation

### 2. Lobby
- A menu screen over a night sky background.
- Six buttons: "출전" (Deploy, the largest), "별 찍기" (Photograph stars), "요정 목록" (Fairy list), "상점" (Shop), "업적" (Achievements), "설정" (Settings)
- Currencies shown at the top: "코인", "보석", "필름"
- The buttons may be placed like the stars of a constellation and joined with lines.

### 3. Photograph stars (space scene)
- The whole screen is a 3D night sky. The player stands in place and looks around with the mouse.
- A camera frame sits in the center. Stars inside the frame are captured.
- A shutter button at the bottom center, with the note "필름 1개 사용" (uses 1 film).
- Remaining film count
- Zoom level indicator (adjusted with the mouse wheel)
- A button to return to the lobby: "로비로"

### 4. Connect stars
- The photo just taken is shown large. The player connects stars in the photo with lines to make a constellation.
- Connected stars and unconnected stars look different.
- The line being drawn right now is dashed.
- Side panel information: "이은 별" (stars connected) count, "그은 선" (lines drawn) count
- Two completion conditions with their status: "별을 3개 이상 잇기" (connect 3 or more stars), "모든 선이 한 덩어리" (all lines form one piece)
- Buttons: "되돌리기" (Undo), "별자리 완성" (Finish constellation)
- Help text: "별을 클릭하거나 끌어서 이어요. 선을 오른쪽 클릭하면 지워져요." (Click or drag stars to connect them. Right click a line to erase it.)
- An exit button: "나가기". The photo is saved when the player leaves.

### 5. Fairy birth (reveal abilities and name the fairy)
- Left: the newborn fairy with the constellation the player made floating above it
- Right: the randomly rolled abilities
  - Role (example: "원거리")
  - "체력" (HP) and "공격력" (Attack) numbers
  - Skill name and a one line description (example: "유성우", "넓은 범위의 적들에게 피해를 줘요")
- A name input labeled "이름". Add a hint that leaving it empty gives an automatic name such as "원거리 3호".
- Button: "이 요정으로 확정" (Confirm this fairy)

### 6. Squad selection
- The player's fairies are laid out as cards. The player clicks the ones to deploy.
- Each fairy card shows: the fairy, name, role, skill name, HP, Attack
- Selected fairies are clearly marked.
- Selected count (example: "2 / 3명")
- Where this run goes (example: "첫째 묶음, 스테이지 1부터 10까지")
- Warning text: "지면 출전한 요정이 모두 사라지고, 번 코인도 가져가지 못해요." (If you lose, every deployed fairy disappears and you keep none of the coins earned.)
- Buttons: "출전하기" (Deploy), "로비로" (Back to lobby)

### 7. Battle
- Most of the screen is a 3D battlefield seen from a quarter view, looking down at an angle. Fairies are on the left, enemies on the right.
- The battlefield has a few pieces of cover that fairies hide behind.
- HP bars above fairies and enemies
- The mouse is hovering over one fairy, so that fairy's constellation and name float above it.
- Top left: group name, stage number, wave progress (example: "2 / 3")
- Top right: coins earned this run, and a "후퇴" (Retreat) button
- Bottom left: a cost gauge (example: "6 / 10"). It fills over time.
- Bottom right: three skill cards. Each card shows the skill name, the name of the fairy who owns it, and the cost number. A card the player cannot afford looks dimmed.

### 8. Battle result
- There are three cases. Build them on the same layout.
  - Victory: "묶음을 깼어요"
  - Retreat: "후퇴했어요"
  - Defeat: "모두 쓰러졌어요"
- Information: how far the run got, coins brought back, fairies kept, fairies lost
- Buttons: "로비로" (Back to lobby), "다시 출전" (Deploy again)

### 9. Fairy list
- Left: the list of owned fairies and the storage count (example: "6 / 10")
- Right: details of the selected fairy
  - The fairy's constellation, shown large
  - Name, role, skill
  - HP number and a "체력 강화" (Upgrade HP) button that costs coins
  - Attack number and a "공격력 강화" (Upgrade Attack) button that costs coins
  - A "능력 다시 뽑기" (Reroll abilities) button that costs gems
  - A "떠나보내기" (Release) button
- It works well if this looks like one page of a field guide.

### 10. Shop
- Currencies shown at the top: "코인", "보석", "필름"
- Three items bought with coins: "필름 1개" (1 film), "출전 수 늘리기" (more deploy slots), "보관 한도 늘리기" (more storage)
- Bought with gems: "꾸미기" (cosmetics), the color of constellation lines
- Prices are not decided yet. Leave the number slots empty.
- A button to return to the lobby: "로비로"

### 11. Achievements
- Find the twelve zodiac constellations: laid out as 12 cells. Found constellations show their shape, unfound ones are hidden. Progress (example: "3 / 12")
- Other achievements in a list: battle, collection and growth achievements. Each has a name, a progress bar, and a "보상 받기" (Claim reward) button once complete.
- Rewards are coins and gems.
- A button to return to the lobby: "로비로"

### 12. Settings
- Sound: "배경 음악" (music volume) and "효과음" (sound effects volume) sliders
- Display: "전체 화면" (fullscreen) toggle, "화면 크기" (resolution) picker
- Button: "저장하고 돌아가기" (Save and go back)

---

## Follow-up lines

- After the first screen: "Keep the colors, typeface and button shapes of this screen exactly, and make the next screen."
- If it feels too heavy: "Make it rounder and cuter, like a picture guide for children."
- If the UI covers the background: "Make the UI smaller, move it to the edges, and keep the battlefield in the middle clearly visible."
