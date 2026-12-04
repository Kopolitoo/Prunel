# Manual tests

*Version française : [manual-tests.fr.md](manual-tests.fr.md).*

Prunel cannot be tested automatically: these tests are done by hand, with an eyetracker. Run
the ones that match what a pull request changes, and say in the pull request which ones passed.

Before testing, turn on "Detailed log" (Settings, System, "General" tab): the log lines
mentioned below are only written with this option. Log: `%LOCALAPPDATA%\Prunel\prunel.log`.

## 1. Movement and fixed gaze

Stare at a button, the circle freezes (white border, options icon) and the cursor
goes to the button; look elsewhere, it moves again. With "Direct click" on ("Fixation" tab), keeping the
gaze on the button fills a ring, then a left click is made. The log notes each switch to fixed
gaze and each direct click.

In a corner of the screen (for example top left), stare at a point near the corner: the options
icon also triggers when the gaze lands a little beside it (zone up to 2.5 times the icon). In the
middle of the screen, nothing changes. Looking inside the circle does not trigger the icon.

## 2. Action choice

Stare at a file in File Explorer, look at the options icon, the black screen shows
the enlarged area; look at "Double click": the black screen disappears and the file opens,
without touching the mouse.

Double click pause (issue #59): Settings, "Delays" tab, "Double click pause" at 200 ms. In the
browser, open three tabs, double click on the close button (×) of one of them: two tabs close.
Set it back to 0 ms: a file in File Explorer still opens with a double click.

## 3. Menu and pause

Look at the bottom, off the screen: the menu bar appears: buttons only, with no
dark background behind them, and clearly spaced (also in the keyboard's menu bar). Look at "Pause":
everything stops. Look at the bottom again: only "Resume" shows, and the circle
stays hidden, even when looking quickly away (issue #49). After "Resume", the circle comes back. All with the
eyes only. Escape also goes back to movement mode.

## 4. Magnifier

Stare at a small check box, look at the options icon, then "Magnifier" in the
crown: the area appears enlarged ×4. Stare at the box on the picture: the action choice opens,
the cross is on the box; "Left click" checks it. There is no need to look away and come back:
if the gaze is already on the box when the picture appears, the action choice opens after the
usual delay (issue #91).
"Magnifier delay" ("Magnifier, drag" tab): set it to 0.3 s, the action choice opens faster
from the magnifier, while fixed gaze in movement mode keeps the "Fixation delay". An older
settings file starts with the magnifier delay equal to its fixation delay. With "Magnifier before action" on ("Magnifier, drag" tab), the magnifier opens right after the options icon.

## 5. Modifiers and drag and drop

In File Explorer, stare at a file, open the action choice, look at "Ctrl" (green
border) then "Left click"; do it again on another file: both are selected. Then stare at a file,
choose "Drag left" (four arrows, badge L), look at the destination folder (the dotted
line follows), stare at it, refine in the magnifier: the file is moved. The "back" button on the
right cancels. Drop point close to the start (a neighbouring file): in the magnifier, a small
cross (smaller than the one of the action choice) marks the start point; a fixation on it is
a normal drop point. Drop point far away: no cross. After choosing "Drag left", keep the gaze
still where the icon was: after the fixation delay, the magnifier opens there, without looking
away first (issue #179).

## 6. Settings

Menu, "Settings": the black screen opens on the Gaze tab. Keep the gaze on the "+"
of the smoothing: the value goes up by one step every 0.4 s. Look at the Fixation tab, then the
direct click switch: it turns blue, knob on the right, "Yes". "Default", then "Yes": the values
of the tab come back. The caregiver clicks a value, types 0.5 then Enter. "Back" goes back to
movement mode. Starting Prunel a second time does nothing (see the log).

## 7. Scrolling

Open a long web page, stare at the text, open the action choice then "Scroll"
(left, top). The white circle stays in place. Look inside the circle: nothing moves. Look a
little below the circle: the page goes down slowly; lower: faster. Above: it goes up. "Back" on
the right edge goes back to movement mode. At low speed, the page must slide without small
jumps, and start and stop gently; without having clicked in the page first, it must scroll
anyway (the log notes the window made active and the state of the Windows wheel setting).
Open scrolling again and look straight below the circle, without passing through it: the page
must start going down within half a second, without moving the gaze. Each start must be gentle:
slow at first, then faster over about a second and a half; just outside the circle, very slow.
Look off the screen on the right for one second: back to movement mode. Look off the screen
above, below and on the left: it still scrolls at full speed in that direction. Open scrolling
again and say "Escape" to Dragon: back to movement mode. With a menu of a program open under the
circle, Escape in scroll mode must not close that menu (Prunel keeps the key). Same with the
gaze keyboard open: Escape closes the keyboard only.

## 8. Icon configuration

Menu, "Settings", "Action choice" tab, "Configure the icons". Look at the "−" of the left
click (top left of the crown) then the one of the right click: both slots become empty ("+").
Look at the first one: the list offers all the actions of the crown; choose "Right click". Do
the same with the other slot and "Left click": the two actions have swapped places. "Back", then
in the action choice, the two icons are in their new place. Removing "Cut" leaves a greyed slot
at the top of the action choice. "Default" in the "Action choice" tab puts everything back.

## 9. Screen sizes

Screen at 1920 × 1080, 100 %. At the first start, the log notes "updated to
version 7" and the detected screen; the circle, the icons and the menu bar look the same size as
before in 4K. "Display" tab: "Detected screen" gives the resolution, the scaling and the text
size; "Interface size" at 150 % enlarges the circle, the icons and the menu. While Prunel runs,
change the resolution, then the scaling (125 %), then the Windows text size: each time, the log
notes the change and the sizes adapt (an open action choice or magnifier closes, back to
movement mode; the pause, the game and the settings stay open).

## 10. Gaze keyboard

In Notepad, open the menu, "Keyboard": the keyboard appears at the bottom. Look at
keys: they light up, flash and the text is written ("é" from the accents page). Look above the
keyboard: the circle comes back and fixed gaze works. Fix your gaze on the text until fixed gaze
starts, then look straight at Delete: it lights up and acts after the usual delay, without
looking beside it first (issue #189). Type for a while on the top
right keys: the Close button, clearly apart from the keyboard, is never triggered by mistake
(same below the keyboard when it is at the top). Look below the screen: the keyboard bar
opens and the keyboard slides up above it; "Up / down" puts it at the top (it reopens there next
time), "Size" shows "Custom", then "Small" (60 %), "Large" (100 %) and "Custom" again (remembered when
the keyboard reopens); in Settings, "Keyboard size" moves by 5 % (30 to 100 %): set 80 %, the
keyboard bar shows "Custom" and the keyboard opens at 80 %, "Pause" hides it until resuming. In the icon configuration,
place "Keyboard" on the crown: in the action choice, this button opens the keyboard. In Notepad with several lines of text,
fix your gaze in the middle of a line (Notepad not active, or another window in front), choose
"Keyboard": the text cursor goes to that place and typed keys are written there. With the
keyboard open, fix your gaze on another place of the text and choose "Keyboard" again: the
keyboard stays open, the text cursor goes to the new place and typed keys are written there
(issue #133).

## 11. Word prediction

Interface in French. In Notepad, open the keyboard and type "bo": the boxes
suggest "bon", "bonne"…; look at "bonjour" (after "bonj"): "bonjour" and a space are written.
"ete" suggests "été". "pr" suggests short words ("pris", "près"…) before "prendre". Type an invented word ("zorglub"): the 1st box shows "+ zorglub" in amber;
look at it: a space is written, and typing "zo" suggests the word. Type "2026": no "+" box
appears; type "mp3x": "+ mp3x" appears. Write "je suis" twice (typing
"suis" in full then a space): after "je" and a space, the 1st box suggests "suis". After closing
Prunel, `%APPDATA%\Prunel\personal-dictionary.json` contains the word.

Short words first (issue #122): in the settings, "Interface" category, "Prediction" tab, "Short
words first" shows 1.3 (also after updating from an older version). Set it to 2.0, type "pr":
only short words; set it to 1.0, type "pr": the most common words, long ones included
("prendre"…). "−" stops at 1.0, "+" at 2.0. "Default" brings back 1.3.

## 12. Keyboard options

Keyboard open, look below the screen: the keyboard bar also shows "Input box" and
"Keyboard layout". "Input box": the border turns green, a band appears above the keys; type
"hello everyone": the band shows it; an arrow empties it. "Keyboard layout": the list shows the
layouts, the one in use with a green border; "Back to the keyboard" goes back to the keyboard.
Settings, Prediction tab, "My words": "zorglub" (added in step 13) is in the list; look at it: it
disappears; "Back to the settings" goes back to the Prediction tab. Typing "zo", it is no longer
suggested.
"Transparency" (shows "0 %"): look at it: "25 %", the keyboard backgrounds let the window behind
show through; again: "50 %", "75 %", then "0 %" (opaque as before). At 75 %, the letters,
the green flash and the hover stay clearly visible. Close and reopen Prunel: the value is kept.

## 13. English keyboard

Keyboard open, "Keyboard layout": the list shows "English QWERTY" and
"Français AZERTY"; choose "English QWERTY": QWERTY letters, and with the interface in French,
"bonj" still suggests "bonjour". Settings, General, "Language" → English; back to the keyboard:
"th" suggests "the", "that", "this" (or close), "don" and "don'" suggest "don't".

## 14. Settings profiles

Settings, System, Profiles, "Save the current settings": the gaze keyboard
appears with the name page; type "Evening", look at "Save": the message gives the name of the
profile, and the file appears in `Documents\Prunel\Profiles`. Change the circle
radius (Display). Profiles, "Load a profile": the list shows the profile; look at it: "Load the
profile …?"; "No" changes nothing; "Yes" restores the old radius and creates "Automatic backup".
Loading "Automatic backup" restores the changed radius.

## 15. Sound feedback

Settings, "Interface", "Sound" tab: both switches are off; nothing makes a sound. Turn on
"Key sound": open the keyboard and type: a short high "tick" for each key (also with key
repeat), but no sound for the menu or the action choice. Turn it off and turn on "Button sound":
the keys are silent; the options icon, the action choice, the menu buttons and the settings
buttons make a short two-note sound. Turn both off: silence again. Restart Prunel: the choices
are kept.

## 16. Menu hover (issue #97)

Right-click on the desktop, then in File Explorer, to open a context menu. Stare at an item of
the menu: when the circle freezes and the cursor joins it, the item is highlighted, as with a real
mouse; on an item with a small arrow, the sub-menu opens. Same test with "Mouse tracking" on
(the highlight follows the gaze), and in game mode "direct". The cursor stays exactly where the
circle is (no one-pixel shift).

## 17. New word after a click (issue #96)

Open a web page with a form of several fields (or two text boxes). Open the keyboard, click in
the first field and type a few letters, without a space. With the gaze, click in the second
field: the suggestion boxes become empty at once. Type a letter:
the suggestions start from this letter alone, not from the word of the first field. Same test
with a click said to voice recognition, and with a real mouse. Typing several words in the
same field without clicking still works as before (next-word suggestions after a space).
Type a few letters again, then press an arrow key (or Delete) on a real keyboard, or say it to
Dragon: the suggestion boxes become empty too. Pressing Shift or Ctrl alone changes nothing.

## 18. Gaze steadiness in the Diagnostic window (issue #86)

Open the settings, "Tools" tab, "Diagnostic". Below the screen thumbnail, three lines "Top",
"Middle" and "Bottom" show numbers that grow while you look at the screen. Hold your gaze on a
point near the top edge for about 20 seconds, then in the middle, then near the bottom edge:
the "measures" count grows in the matching line. Close your eyes for one second: "losses" grows
in the band you were looking at. "Reset the measures" puts everything back to 0. Close and
reopen the window: everything starts from 0 again. No new file appears in
`%LOCALAPPDATA%\Prunel\` and the log holds no gaze position.

## 19. Automatic pause

Gaze and voice only: no need to touch the mouse or the USB cable.

1. Settings, "Gaze" category, "Pause" tab: "Automatic pause" is on, "Delay before the pause"
   is 10 s. "−" and "+" change it by one second at a time (issue #160). Set the delay to 5 s,
   then go back to movement mode.
2. Close your eyes (or turn your head away from the eyetracker) for about 6 seconds, then look
   at the screen again: the circle is gone and a round "Resume" button is in the middle of the
   screen. Elsewhere on the screen, nothing is clicked and the cursor does not move.
3. Look at "Resume": its ring fills up, then the circle comes back (movement mode).
4. Close your eyes for only 3 seconds: no pause.
5. Look below the screen for 6 seconds: the menu opens, no automatic pause. Close the menu.
6. Open the gaze keyboard, close your eyes 6 seconds: automatic pause, the keyboard is hidden;
   after "Resume", the keyboard comes back.
7. Automatic pause again, then look below the screen: the menu shows only "Resume" and the
   centre button disappears; let the menu close: the centre button comes back. Escape (said to
   Dragon) also goes back to movement mode.
8. Open the settings and close your eyes 6 seconds: no pause (the settings stay open). Same in
   the magnifier and the action choice.
9. Turn "Automatic pause" off: closing your eyes no longer starts it. Put the delay back to
   10 s (or "Default"). The log says "Automatic pause: gaze lost for 5 s" and holds no gaze
   position.

## 20. "Back" buttons on the right edge (issue #53)

Gaze only. For each screen below, look at the right edge of the screen at the height of
"Back", between the button and the edge, then a little beyond the edge (off the screen): the
button lights up, its ring fills up, and it goes back as usual.

1. Action choice: "Back" goes back to movement mode.
2. Magnifier (from the action choice): "Back" goes back.
3. Drag and drop, choosing the drop point: "Back" cancels. A drop point elsewhere still works.
4. Scroll: "Back" ends scrolling. Looking off the screen on the right still ends it after one
   second.
5. Settings: "Back" (middle of the right column) goes back to movement mode. "Default", above
   it, does not react to a gaze off the screen.
6. Settings, "Configure the icons": "Back" goes back to the settings. Lists ("Keyboard layout",
   "My words", profiles): "Back" goes back.
7. Gaze keyboard: staring just next to the "Close" cross (left of it, below it, or at the
   right edge of the screen) closes the keyboard. Typing on the top row of keys never closes it.
8. Look off the screen far to the right (a hand width or more) or well above or below "Back":
   nothing happens. In movement mode, the menu still opens when looking below the screen.

## 21. Keyboard page keys toggle back (issue #106)

Gaze only, gaze keyboard open on the letters page.

1. Look at "123.!" and keep looking: the numbers page appears ("ABC" at the same place), then
   after twice the key delay (slower than typing) the letters page comes back, then numbers again… Look away: it stops.
2. Same with "[(/": symbols, then back to letters (not to numbers, although "123.!" is at that
   place on the symbols page).
3. Same with "À,È,Ê" (accents ↔ letters) and, from the numbers page, "F1..F12" (F keys ↔
   numbers).
4. Look at "123.!", then look away and back at "ABC": it goes to the letters page as usual.
5. Works the same with "Repeat" off (Settings, keyboard tab).

## 22. Black screen fades in and out (issue #116)

Gaze only.

1. Stare at a point in movement mode: the action choice black screen comes in gently (about
   0.2 s) instead of at once. The buttons work right away.
2. "Back": the black screen fades out (about 0.15 s), the real screen comes back without a
   flash. Same after a left click: the click happens as usual (a link opens, a field gets the
   focus).
3. Magnifier (from the action choice or directly): its black screen also fades in and out. The
   photo of the action choice and of the magnifier never shows the black screen itself.
4. Scroll and drag and drop from the action choice: the black screen fades out while the mode
   starts; scrolling and dropping work as before.
5. "Configure the icons" (settings, "Action choice" tab) and the keyboard lists: they fade in; changing page in a
   list does not fade again.

## 23. "About" tab (issue #92)

1. Settings, "System" category: the last tab is "About". It shows "Prunel", "Version 0.5.0"
   (the number of the installed version, without "+" and letters after it), the two buttons
   "Website" and "User guide", and on the right the author's picture with "Created by
   Kopolito" and "with the help of Claude, an AI by Anthropic" below it. There is no "Default" button. Looking at the picture does nothing.
2. Look at "Website": the default browser opens the Prunel site (the English page when the
   interface is in English, the French page in French) and Prunel is back in movement mode.
3. Open the settings again, "About" tab, "User guide": the browser opens the user guide on
   GitHub, in the interface language.
4. Switch the language (General tab) and come back: texts and addresses follow the language.

## 24. Circle colours (step color-themes)

1. Settings, "Interface" category: a "Colours" tab comes right after "Display", with three
   rows: "Circle colour" (Grey), "Circle thickness" (100 %), "Reinforced contrast" (no). With
   these values the circle looks exactly as before. Below them, a preview: a dark panel and a
   light panel, each with a "Movement" circle and a "Fixed gaze" circle with a green ring two
   thirds full. The preview has the real size of the circle and is not a gaze target.
2. Look at "+" on "Circle colour": one look = one colour further (White, Yellow, Green, Light
   blue, Dark blue, Purple, Pink, then Grey again); keeping the gaze on "+" does not run through the list. "−"
   goes back. Clicking the value with the mouse does not open a text box. The preview changes
   colour at once, and also follows thickness and contrast (steps 4 and 5).
3. Choose Yellow, go back to movement mode: the circle is yellow; in fixed gaze it is yellow
   too, more visible. In scroll mode it is yellow and paler.
4. "Circle thickness" 200 %: the lines are twice as thick; 50 %: thinner. It stops at 50 and
   400 %.
5. "Reinforced contrast" yes: the circle is opaque with a black edge on both sides, on a white
   page as on a dark one; the progress ring of a direct click is thicker.
6. "Default": the three rows go back to Grey, 100 %, no. Restart Prunel: the choices are kept.
   An older settings file (version 18) opens with the usual circle.

## 25. Night mode (step color-themes)

1. Settings, "Colours" tab: a fourth row "Night mode" (no). The four rows and the preview fit on
   the page without overlapping.
2. Turn it on: at once the settings texts become light grey instead of white, the switches a
   darker blue, the progress bars a darker green. The circle colour does not change.
3. Back to movement mode: the options icon (fixed gaze) is grey with a darker green flash; the
   progress ring of a direct click is darker green.
4. Open the menu bar, the action choice, the magnifier, the keyboard (with the input box) and
   the keyboard list: symbols and texts are light grey, flashes and rings darker green, the
   gaze circle of the full-screen modes darker green, the "+ myword" cell a darker amber.
5. Turn it off: everything is back to the day colours (at the next opening of each screen).
   Restart Prunel: the choice is kept. "Default" of the tab turns it off.

## 26. Separate capture radius (issue #123)

1. Settings, "Display" tab: a second row "Capture radius" (same value as "Circle radius",
   8.8 % on a new installation). The five rows are a bit closer together, and the
   "Screen detected" text below them is fully visible above the bottom of the page.
2. "Circle radius" 3 %, "Capture radius" 6 %. Back to movement mode: the circle that follows the
   gaze is small. Stare at a point: the fixed gaze circle has the same small size.
3. Action choice and magnifier: the photo is the size of a 6 % circle; the crown icons do not
   overlap the photo.
4. "Capture radius": "−" stops at 4 %.
5. An older settings file (version 22) opens with "Capture radius" = its "Circle radius" (at
   least 4 %): nothing changes. "Default" of the tab puts both back to 8.8 %.

## 27. Round photo (issue #143)

1. Middle of the screen: open the action choice. The photo is a circle with a thin grey ring,
   the cross is in its center; the crown icons do not overlap it.
2. Magnifier from there: the picture is a circle too. Staring at the target in it opens the
   action choice on the right point; staring at the black corners around the circle does nothing.
3. Near the left edge of the screen (a desktop icon), then in the bottom-right corner (clock of
   the taskbar): the circle is cut flat on the side of the screen edge, the cross is still in
   the center, and the magnifier still reaches the target.
4. Settings, "Action choice" tab, "Configure the icons": the grey preview is round, its text fits inside.

## 28. Hold a mouse button (issue #126)

1. Icon configuration: the list of the crown shows "Hold left" and "Hold right" (padlock, badges
   L and R). Place "Hold right" on a slot.
2. In Paint, stare at the canvas, choose "Hold right": the action choice closes, a square
   "Release the button" button appears on the right edge. Move the gaze: a line is drawn (right
   button colour) where the cursor goes. Small gaze jitter at rest: the cursor does not move.
3. The button is twice the size of the other icons. A short glance at "Release the button" (no
   ring to wait for): the line stops, back to movement mode (circle back).
4. Same with "Hold left", then press Escape (or say "Escape" to Dragon) while drawing: the
   button is released, back to movement mode.
5. While drawing, close the eyes about 2 s: the button is released. A normal blink does not
   release it.
6. With Ctrl lit in the action choice, "Hold left": Ctrl is held too, and released with the button.
7. In Back to Bed: "Hold right" moves the character towards the gaze.

## 29. Call bell on the computer (step call-bell)

1. Open the menu from movement mode: "Shortcuts", then the "Call" button (bell) of the column. Look at
   it: a "ding-dong" rings on the computer for about 6 s, "Call sent" shows above the bar, the
   menu stays open.
2. Look at "Call" again within 5 s: nothing rings, "Call already sent". After 5 s it rings again.
3. Settings, "Actions" category, "Bell" tab: change the duration (2 s, then 15 s) and the volume
   (30 %, then 100 %): the next call follows them. "Default": yes, 6 s, 80 %.
4. Turn "Computer bell" off, then "Call": nothing rings, "No bell is on (settings, Bell tab)".
5. With "Button sound" on (Sound tab): during the ringing, looking at other menu buttons does not
   cut the bell.
6. Open the gaze keyboard, then its bar (look below the screen): a "Call" button is there too,
   and rings.
7. From the pause: the bar only shows "Resume" (no bell). From game mode: "Call" is in the Shortcuts column.
8. With a Bluetooth speaker as the Windows output: the bell rings in the speaker.
9. Windows volume at 20 %, then "Call": the volume goes up to 80 % during the ringing, then back
   to 20 %. Same with the sound muted: unmuted while ringing, muted again after. Windows volume
   at 90 %: unchanged. "Windows volume while ringing" at 0: the volume is never touched.
10. Quit Prunel during the ringing: the Windows volume comes back.
11. "Bell" tab (issue #162): a small "Test" button is below the four settings. Look at it: the
    bell rings with the current duration and volumes, "The computer bell rings" shows below the
    button. Change the duration or the volume, then "Test" again: the sound follows. Turn
    "Computer bell" off: "Test" still rings. Keeping the gaze on "Test" rings only once.

## 30. Call bell on an Alexa speaker (step call-bell, part 2)

Needs the Voice Monkey setup of the user guide (skill, routine trigger, Alexa routine, token).

1. Settings, "Actions" category, "Alexa" tab: "Token: none", "Device: none". "Test": message
   "paste the token and the device first".
2. Copy a wrong text with a space, "Paste token": "The clipboard holds no token…".
3. Copy the token, "Paste token": "Token: saved (encrypted)". Open `settings.json`: the token is
   not readable in clear. `prunel.log` does not contain it.
4. Copy the routine trigger id, "Paste device": the id is shown. "Test": "Test in progress…",
   then the Echo rings and "Voice Monkey started the routine". Note how many seconds it takes.
5. Turn "Alexa bell" on. Menu, "Call": "Calling…", then "Call sent"; the computer and the Echo
   ring.
6. Paste a wrong token, "Test": "the token is refused". Paste the right one again.
7. Unplug the internet (or Wi-Fi off), "Call" with the computer bell OFF: after up to 10 s, "The
   bell failed: the computer rang instead", and the computer rings. With the computer bell ON:
   "Call sent, but one bell failed".
8. Save a profile, change the token, load the profile: the current token stays.

## 31. Quit from the "General" settings tab

1. Settings, "System" category, "General" tab: in the bottom-right corner of the
   screen, the "Quit Prunel" button (power symbol). Nothing overlaps (the
   explanation above stays readable).
2. Look at "Quit Prunel": the question "Quit Prunel?" appears with "Yes" and "No" much higher
   up. Keeping the gaze where the button was does not answer the question.
3. Look at "No": the "General" tab comes back, Prunel keeps running.
4. Do it again, then look at "Default" during the question: the "Restore the default values…"
   question replaces it. Look at "No".
5. Do it again and look at "Yes": Prunel closes (no circle any more, no mouse button or key
   left pressed); the log says "Settings: Prunel exit requested".
6. In French: the button is called « Quitter Prunel ».

## 32. Game anti-jitter (issue #124)

1. Before installing: note the "Anti-jitter" value (Settings, "Gaze" tab). Install the new
   version: the "Game" tab shows "Game anti-jitter" (below "Game smoothing") with the SAME
   value; the log says "Settings: updated to version 27 (game anti-jitter)". Nothing changed
   in game mode or movement mode.
2. Set "Game anti-jitter" to 0 (steps of 0.05 %): in game mode, the cursor follows even tiny
   gaze moves; back in movement mode, the cursor behaves as before (the "Gaze" tab value did not
   change).
3. Set "Game anti-jitter" to 2 %: in game mode, the cursor stays still for small gaze moves.
   "Hold right" (if placed on the crown) behaves the same way.
4. Change "Anti-jitter" of the "Gaze" tab: the game value does not change.
5. "Default" in the "Game" tab: "Game anti-jitter" goes back to 0.40 %.
6. In French: « Anti-tremblement du jeu ».
7. "Hold left" and "Hold right" have a light violet background (darker with night mode), in
   the action choice and in the icon configuration screen; looked at, the violet gets lighter.
   The other buttons keep their usual dark background.

## 33. Opening animation of the magnifier and action choice (issue #154)

1. Install the new version. Settings, "Actions" category: the former "Icons" tab is now called
   "Action choice": the "Configure the icons" button, and below it "Opening animation" (on).
2. Fixed gaze → action choice (magnifier before action off): the round picture starts exactly
   on the place you stared at, at its real size, and grows to the center of the screen
   (about a quarter of a second); then the icons, the cross and the gaze circle fade in.
   Looking at an icon during the animation does nothing; once shown, icons work as before.
   The picture moves fast at first and slows down at the end. On a screen faster than 60 Hz,
   the movement can show more images per second (up to 144).
3. Same with "Magnifier before action" on: the magnifier picture grows from the stared place,
   then the "back" icon appears; the fixation on the picture only counts once it is in place.
   Then the action choice opens WITHOUT going back to the real screen: the black screen stays,
   and its picture starts from the point fixated on the magnifier (at the magnifier's size) and
   shrinks to the center. No flash.
3b. Magnifier "back" (coming from the action choice crown) and action choice "Magnifier": same
   smooth move between the two screens, both ways.
4. Near an edge and in a corner of the screen: the picture still starts on the stared place
   (cut flat by the edge) and ends in the center.
5. Turn "Opening animation" off: the screens open at once, as before (black fade only).
6. "Default" in the "Action choice" tab turns it back on (and restores the icon layout). In French: onglet « Choix d'action »,
   « Animation d'ouverture ».

## 34. Background transparency of the magnifier and action choice (issue #155)

1. Install the new version (settings older than version 29). Settings, "Action choice" tab:
   "Background transparency" (100 %) below "Opening animation". The magnifier and the action
   choice have no black background. Set it to 0 %: fully black, as before.
2. Set it to 50 %: the real screen shows, darkened, around the picture of the action choice
   and of the magnifier. The picture, the icons and the gaze circle stay fully visible.
3. Set it to 100 %: no black background at all; only the picture and the icons are drawn over
   the real screen. Icons, magnifier fixation and "back" work as before.
4. The icon configuration screen and the keyboard lists stay fully black.
5. "Default" in the "Action choice" tab puts it back to 100 %. In French: « Transparence du
   fond ».

## 35. Release the held button by a fixed gaze (issue #158)

1. Install the new version (settings older than version 30). Settings, "Gaze" category, "Pause"
   tab: "Release the held button" (1.5 s) below "Delay before the pause".
2. In Paint, "Hold left" (see test 28), draw a line, then keep the gaze still on one spot: after
   about 1.5 s the line stops right there, back to movement mode. Meanwhile a green arc fills
   around the spot (it appears after about 0.3 s, then closes when the button is released). No click follows at once
   (the gaze must leave the spot first).
3. Drag a file in Explorer with "Hold left": look at a folder and keep the gaze still: the file
   is dropped into that folder.
4. Moving the gaze slowly (following a line) does not release the button; neither does a short
   stop (less than 1.5 s).
5. Set it to 0: a still gaze no longer releases the button; "Release", Escape and a lost gaze
   still do. "Default" puts it back to 1.5 s. In French: « Relâcher le bouton maintenu ».

## 36. Opening animation duration and smaller switch (issue #161)

1. Install the new version (settings older than version 31). Settings, "Action choice" tab:
   "Opening animation", then "Animation duration" (0.4 s), then "Background transparency". The
   three rows fit above the bottom of the page.
2. The "Opening animation" switch is smaller than before (about the size of the "Configure the
   icons" button), like every switch of the settings (Pause, Colours, Sound, General…); looking
   at one still turns it on and off, and keeping the gaze on it toggles it only once.
3. Set "Animation duration" to 2 s: the picture of the magnifier and of the action choice grows
   slowly, then the icons appear; they only work once shown. Set it to 0.2 s: very fast.
4. "Default" in the "Action choice" tab puts it back to 0.4 s (same speed as before). In French:
   « Durée de l'animation ».

## 37. My words: fix, add by hand, button in Prediction (issue #163)

1. Settings, "General" tab: no more "My words" button, the language button is on the left.
   "Prediction" tab: a small "My words" button below "Short words first". Look at it.
2. The list shows two buttons at the bottom: "Add a word" and "Fix words". Look at "Add a
   word": the settings open on the Prediction tab, title "Word to add to My words", empty box,
   the gaze keyboard below. Type "zorglub", look at "Save": back to the list, "Word added." in
   green, "zorglub" is there.
3. "Add a word" again: type "zorglub": "This word is already in the dictionary." Type "12": "A
   word needs at least one letter". Type "a b": "One word only". "Cancel": back to the list,
   nothing changes. Escape (said to Dragon) cancels too.
4. "Fix words": each word gets a pencil, the explanation says "Look at a word to fix it". Look
   at "zorglub": the box holds "zorglub", the cursor at the end. Make it "zorglob", "Save":
   back to the list, "Word fixed", "zorglob" instead of "zorglub". Typing "zo" on the keyboard
   suggests "zorglob" (no longer "zorglub").
5. Fix a word into a dictionary word (e.g. "zorglob" → "bonjour"): it leaves the list.
6. "Remove words": the trash cans come back. Looking at a word removes it only after twice the
   activation delay (its ring fills twice as slowly); the other buttons keep the usual delay. "Back to
   the settings" goes back to the Prediction tab.
7. The log only says "My words: ..." / "Prediction: one added word fixed", never the words.

## 38. A symbol in front of each setting (issue #165)

1. Open the settings and go through every tab of the four categories: each setting row has a
   grey symbol on the left of its name (stopwatch for the delays, eye, magnifier, palette,
   keyboard, bell…). No symbol is an empty square.
2. Long names ("Windows volume while ringing", in French « Volume de Windows pendant la
   sonnerie ») go onto two lines and do not run under the buttons; name and explanation stay
   inside the row.
3. The buttons ("−", value, "+", switches) are at the same place as before and work as before.

## 39. Export, merge and replace the dictionary (issue #164)

1. Settings, "Prediction" tab: below "My words", three small buttons "Export", "Merge",
   "Replace", and their help with the folder `Documents\Prunel\Dictionaries`.
2. Add "zorglub" to My words. "Export": the message shows the file
   `EN Dictionary <date>.json` (FR in French: code of the prediction language); it is in the folder (Explorer).
3. Remove "zorglub" from My words. "Merge": the list shows the exported dictionary; look at it:
   back to the Prediction tab, "… merged with My words"; "zorglub" is back in My words.
4. Add "zorglab". "Replace", look at the exported dictionary: the question "Replace My words …?"
   with "Yes / No". "No": nothing changes. Again, "Yes": "My words replaced"; "zorglab" is gone,
   "zorglub" is there. The folder now holds `auto-backup.json`.
5. "Replace" with "Automatic backup" (arrow symbol), "Yes": "zorglab" is back.
6. An empty folder: the list says "No exported dictionary yet". A broken file (Notepad, delete
   half of it): "This file cannot be read: nothing changed".
7. The log only says "Prediction: dictionary merged / replaced (N added words)", never the
   words.

## 40. Back to the letters after an accented letter (issue #145)

1. Open the keyboard, look at the accents key "À,È,Ê": the accents page.
2. Look at "é": it is typed AND the letters page comes back by itself.
3. Keep looking at the same place: the letter now under the gaze is NOT typed until the gaze
   leaves it and comes back.
4. Accents page again, look at « or ! or -: the character is typed and the accents page STAYS.
5. With Shift on, "é" types "É" and the letters page comes back.
6. Same with the English keyboard (QWERTY, accents page "á à â…").

## 41. Settings and Shortcuts buttons of the menu (step shortcuts-menu, issue #151)

1. Open several windows (Notepad, Explorer, a browser). Open the menu: the bar is centered as
   before, and a "Shortcuts" button (grid of squares) shows on its own near the bottom-right
   corner, without touching the bar. A "Settings" button (gear) shows the same way near the
   bottom-left corner, and opens the settings. The bar only has Keyboard and Pause, well apart
   (about twice the old gap); no Game, Call, Mouse tracking, Quit Prunel. Looking at the
   Settings button does not close the menu.
2. Look at "Shortcuts": it gets a green border and a column unfolds above it, from bottom to
   top: Applications, Game, Call, Mouse tracking. The buttons come out from under "Shortcuts"
   and slide up, fast at first and slow at the end (about 0.3 s), all arriving together. They
   do not come back animated when "Call" or "Mouse tracking" is used. With the "Labels"
   setting on, the labels are on the left of the buttons.
3. The button stays under the gaze: it does NOT fold the column until the gaze leaves it and
   comes back. Looking at it again folds the column.
4. While looking at the column, the menu does not close and no gaze circle shows. Look away
   from the bar and the column for one second: the whole menu closes.
5. "Applications": the menu closes and Task View shows the open windows; the circle shows
   above it and a gaze click on a window brings it to the front.
6. "Mouse tracking" in the column: the border changes and the column stays open. "Call"
   rings, the message shows above the bar, the column stays open. "Game" switches to game mode;
   from game mode, the column shows "Quit game" (green border).
7. No "Settings" or "Shortcuts" button: menu opened from the pause (only "Resume"), keyboard
   bar.
8. Small icon size and large icon size (settings): the two corner buttons never cover the bar,
   and the column fits in the screen.

## 42. Choose the buttons of the shortcuts column (issue #147)

1. Settings, "Actions" category: a "Shortcuts" tab (grid symbol) is between "Action choice" and
   "Bell". It shows four rows "Place 1 (bottom)" … "Place 4 (top)", with Applications, Game,
   Call, Mouse tracking at first.
2. "+" on Place 1: Game, Call, Mouse tracking, Quit Prunel, None, then back to Applications.
   The longest word ("Quit Prunel", « Quitter Prunel ») fits between "−" and "+".
3. Place 1 = Quit Prunel, Place 3 = None. Open the menu, "Shortcuts": the column has three
   buttons, bottom to top: Quit Prunel (power symbol), Game, Mouse tracking.
4. "Quit Prunel" in the column: the column disappears and the bar asks "Yes" / "No"; "No"
   brings the bar back (column folded), "Yes" closes Prunel.
5. All four places on None: the Shortcuts button still unfolds and folds (green border), with
   no button above it.
6. "Default" on the tab: back to Applications, Game, Call, Mouse tracking.
7. An older settings file (from 0.5.0): the column has Applications, Game, Call, Mouse
   tracking. In `settings.json`, "Shortcut2": "zorglub" → that place becomes None.
8. Same in French and English (tab « Raccourcis », « Place 1 (en bas) », « Aucun »…).

## 44. Scroll starts closer to the circle (issue #183)

1. Settings, "Scroll" tab: a "Start speed" row (play symbol) under "Maximum speed", 0.5
   notches/s at first, by 0.1 steps.
2. A long web page, action choice, "Scroll". Look just above or below the circle: the page
   scrolls slowly at once, without having to look far. Further away: faster, as before.
3. Back inside the circle: the page stops smoothly. Gaze moving back and forth on the circle's
   edge: no jerks.
4. Start speed 0: the former behaviour (very slow near the circle). Start speed 1, then 2: the
   start is livelier. Start speed above the maximum speed: it scrolls at the maximum speed
   everywhere outside the circle.
5. "Default" on the tab: 0.5 again. An older settings file: 0.5.
6. Same in French and English (« Vitesse de départ » / "Start speed").

## 45. Gaze back after the calibration (issue #187)

0. Settings, "Tools" tab, "Calibration": the question "Start the eyetracker calibration?" with
   its warning, "No" on the left and "Yes" on the right, well below the Calibration button.
   Keeping the gaze where the button was does nothing. "No" → back to the Tools tab. Same in
   French.
1. Settings, "Tools" tab, "Calibration", "Yes". Quit the calibration after a few seconds
   (2026-12-02 on the PCEye 5: the eyetracker then sent nothing until a restart, whatever
   Prunel did; keep a voice command to restart). If the eyetracker does send: the circle
   follows the gaze again within a few seconds.
   Log: "Calibration: tool window "…" (program)", "Calibration: tool closed, back to movement
   mode", "Gaze: reconnecting to the eyetracker (end of calibration)", "Gaze: connected".
2. Same with a full calibration, to the end: same result.
3. A game or another window open behind the settings when starting the calibration: it is
   not taken for the tool (the log names the real calibration window).
4. Close the eyes or turn the head for 15 s in movement mode: after 8 s the log notes
   "Gaze: reconnecting… (no measure for 8 s, attempt 1)". Look back: the gaze works,
   "Gaze: measures back after 1 reconnection(s)". The automatic pause "Resume" button works.
5. Prunel running, any mode (settings open, pause…): start Prunel again (shortcut or voice
   command). No second Prunel; the running one goes back to movement mode and the log notes
   "Second launch of Prunel: repairing (gaze reconnected, movement mode)".

## 46. Home page: plugs, bulbs, 3D printers (step home-control)

Needs Maison started (`lancer.bat` in the MAISON folder). Put each bulb back as it was after
the test.

1. Settings, "Shortcuts" tab, "+" on a place: "Home" comes after "Quit Prunel". Place 4 = Home.
   Open the menu, "Shortcuts": a house button at the top of the column.
2. Home: the page "Home", one button per device; plugs that are on and the bulbs that are on
   have a green border; watts under the plugs that measure them (updated every 3 s without the
   page blinking); an unplugged device and the plug with protection `interdit` are grayed.
3. A plug: it needs the gaze twice as long as "Back" (the ring fills twice as
   slowly), then it switches; the answer of Maison is written in green under the title; the
   border follows. Keeping the gaze on it does nothing more (the gaze must leave it first).
4. The plug with protection `interdit`: nothing happens, ever (grayed, "Never switched off").
5. A plug with protection `si_consomme`, on, using more than its threshold: switching it off asks the question of Maison, "Yes"
   left, "No" right, no button where the plug was. "No" → "Cancelled", the plug stays on.
   "Yes" → switched off. Escape on the question = "No".
6. A bulb: its page. 50 %: on at 50 % (border on "50 %"). Yellow: yellow, same
   brightness. Warm white: white. Switch off: off. Back → the devices. Escape → the devices,
   Escape again → movement mode.
7. A printer: its status is written under the title (Maison says when its plug is off). While printing: green border, "Printing: 42 %" under its name.
8. Stop Maison: the next order says "Maison does not answer"; reopen the page: "Maison does not
   answer at http://127.0.0.1:8765…". Start Maison: within 3 s the devices appear.
9. Same in French and English (« Maison », « Oui » / « Non », colors…). The log has the orders
   ("Home: <device> basculer"), never a gaze position.

## 47. Consumption history from the Home page (step home-history)

1. Home page: a "Consumption history" button (chart symbol) at the bottom, between the page
   arrows; it takes the usual delay, not the doubled one.
2. Look at it: the default browser opens Maison's history page; Prunel goes back to movement
   mode (the circle follows the gaze in the browser). Log: "Home: consumption history opened".
3. Maison stopped: the browser shows its error page; Prunel is not blocked.
4. Same in French and English (« Historique de consommation »).

## Full installation (Setup.exe, UI access)

Use the `Prunel-setup-…` zip of the automatic build (Actions page of the pull request,
"Artifacts") or the `Prunel-x.y.z-setup.exe` of a draft release. Keep another way to click
(voice, mouse) during the installation.

1. Double-click `Prunel-…-setup.exe`. Windows may say "unknown publisher" ("More info", "Run
   anyway"), then asks "Yes" for administrator. The installer speaks the language of Windows;
   click "Install", then "Finish" with "Launch Prunel" ticked: Prunel starts and the log says
   "UI access: yes".
2. `C:\Program Files\Prunel` exists, Prunel is in the Start menu and in "Settings > Apps"
   of Windows. The installer showed one page, "Create a desktop shortcut" ticked, with an
   "Install" button (no extra "Next"): a Prunel shortcut is on the desktop and starts it.
   Running the installer again with the box unticked removes nothing by itself, but uninstalling
   removes the desktop shortcut. Pinning by hand (Start menu, right click on Prunel, "Pin to
   taskbar") works.
3. Open the Windows Start menu: the gaze circle stays visible above it, and a fixed gaze then a
   left click opens an item of the menu.
4. Start Notepad as administrator (right click, "Run as administrator"): a click by gaze puts
   the text cursor in it, and the gaze keyboard types in it.
5. Run the installer again (update): no question about closing Prunel (it is closed), same
   result, settings unchanged.
6. Uninstall it from "Settings > Apps": the folder, the shortcut and the certificate "Prunel
   local signature" (`certlm.msc`, "Trusted Root Certification Authorities") are gone; the
   settings are still in `%APPDATA%\Prunel`.
7. Visual Studio (F5) still works as before, with "UI access: no" in the log.

## Coming from GazeBar (version 0.3.0)

On a computer where GazeBar 0.2.0 is installed with Setup.exe, with "Start with Windows" on,
a personal word and a saved profile:

1. Run `Prunel-…-setup.exe`. GazeBar is closed without a question; Prunel starts.
2. `C:\Program Files\Prunel` exists (with the `Eyetracker` folder if GazeBar had one);
   `C:\Program Files\GazeBar` and the "GazeBar" Start menu shortcut are gone; "Settings > Apps"
   shows only Prunel.
3. The settings are the same as before (circle size, language…), the personal word is
   suggested, and the profile is in the list. `%APPDATA%\Prunel`, `%LOCALAPPDATA%\Prunel` and
   `Documents\Prunel` exist, the `GazeBar` ones no longer; the log says "Former name: …
   renamed GazeBar -> Prunel".
4. Restart Windows: only Prunel starts (no error about a missing GazeBar.exe).
5. In `certlm.msc`, "Trusted Root Certification Authorities": "Prunel local signature" is
   there, "GazeBar local signature" is gone.

## Before publishing a version

Download `Prunel-0.1.0-setup.exe` of the draft release (its only file) and run the "Full
installation" test above with it. Also check: the gaze works, the gaze keyboard suggests words,
`C:\Program Files\Prunel` holds no `Tobii.*.dll` (unless an `Eyetracker` folder was copied there
by hand), and the first lines of `%LOCALAPPDATA%\Prunel\prunel.log` say "Prunel 0.1.0 starting"
(the number of the version).
