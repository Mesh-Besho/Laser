DECLARE SUB AddLaser (x%, y%, t%)
DECLARE SUB AddTarget (x%, y%, s%, h%)
DECLARE SUB DoDeadShip ()
DECLARE SUB DoScoreBoard ()
DECLARE SUB DrawSpotLight (l%)
DECLARE SUB FuzzPal ()
DECLARE SUB LevelStart (l%)
DECLARE SUB DoHealth ()
DECLARE SUB ErrorReport (a%, a$)
DECLARE SUB DoLasers ()
DECLARE SUB DrawLasers ()
DECLARE SUB DestroyLaser (n%)
DECLARE SUB Menu ()
DECLARE SUB DoFPS ()
DECLARE SUB DoFile ()
DECLARE SUB ScrollRight ()
DECLARE SUB ScrollLeft ()
DECLARE SUB ScrollUp ()
DECLARE SUB ScrollDown ()
DECLARE SUB DestroyTarget (n%)
DECLARE SUB YouWin ()
DECLARE SUB DoTargets ()
DECLARE SUB DrawTargets ()
DECLARE SUB InitTargets ()
DECLARE SUB DoMouse ()
DECLARE SUB Print3D (l%, t$, x%, y%)
DECLARE SUB DrawOther ()
DECLARE SUB DrawPlace ()
DECLARE SUB Initialize ()
DECLARE SUB DrawMouse ()
DECLARE SUB HandleMouse ()
'$INCLUDE: 'DirectQB.BI'
DIM SHARED Pal AS STRING * 768
DIM SHARED TMPPAL AS STRING * 768
DIM SHARED NULLPAL AS STRING * 768
DIM SHARED LastLB
DIM SHARED Gun, Bullets, Diff, Text$, TextTime
DIM SHARED Moving, ReadingFile, SoundWorks
DIM SHARED FilePause, FilePauseSoFar
DIM SHARED FPath$, CursorCol, TargetColDir, Health, MaxHealth, SHouldHealth
DIM SHARED LaserChargeCol(150), LaserChargeColBlue(150), LaserChargeColGreen(150)

CONST GoRight = 1
CONST GoUp = 2
CONST GoLeft = 3
CONST GoDown = 4

CONST DifHard = 3
CONST DifMed = 2
CONST DifEasy = 1
 
CONST DemoMode = 1

TYPE TargetT
Hitsleft AS INTEGER
x AS INTEGER
y AS INTEGER
Exploding AS INTEGER
SpecialBonus AS INTEGER
Score AS INTEGER
END TYPE

TYPE Lasert
x AS INTEGER
y AS INTEGER
Exploding AS INTEGER
Charging AS INTEGER
Score AS INTEGER
Hitsleft AS INTEGER
Hurts AS INTEGER
ChargeUp AS INTEGER
END TYPE

DIM SHARED Targets, Level, Vhange, Score&, MGBullets, ABExp, Lasers
DIM SHARED FPS, LastTime$, LFps, DebugOn, SpotX%, SpotY%, Spotxa%, Spotya%
DIM SHARED Target(100) AS TargetT
DIM SHARED Laser(100) AS Lasert
Initialize
Menu
startagain:
InitTargets

DO                                              '------ MAIN LOOP -------'
DoFile
DrawPlace
DoTargets
DoLasers
DoHealth
IF Vhange = 1 THEN GOTO exitit
DrawTargets
DrawLasers
DrawOther
DrawMouse
DoMouse
DoFPS
DQBcopyLayer 1, 0
a$ = INKEY$
IF a$ = "d" OR a$ = "D" THEN
IF DebugOn = 1 THEN DebugOn = 0: GOTO Debuged
DebugOn = 1
END IF
Debuged:
IF a$ = "c" OR a$ = "C" THEN
FOR n = 1 TO Targets
Target(n).Hitsleft = 1
NEXT
END IF
IF a$ = "e" OR a$ = "E" THEN
FOR n = 1 TO Targets
Target(n).Exploding = 1
NEXT
END IF
LOOP UNTIL a$ = CHR$(27)

DQBclose
END
exitit:
Vhange = 0
CLOSE #1
GOTO startagain:

SUB AddLaser (x, y, t)
Lasers = Lasers + 1
n% = Lasers
Laser(n%).x = x
Laser(n%).y = y
Laser(n%).Score = 5000
Laser(n%).Exploding = 0
SELECT CASE t
CASE 1
Laser(n%).Hitsleft = 3
Laser(n%).Hurts = 100
Laser(n%).ChargeUp = 64
CASE 2
Laser(n%).Hitsleft = 5
Laser(n%).Hurts = 300
Laser(n%).ChargeUp = 64
CASE 3
Laser(n%).Hitsleft = 20
Laser(n%).Hurts = 30
Laser(n%).ChargeUp = 20
END SELECT
END SUB

SUB AddTarget (x, y, s, h)
Targets = Targets + 1
n% = Targets
Target(n%).x = x
Target(n%).y = y
Target(n%).Score = 100
Target(n%).Exploding = 0
Target(n%).Hitsleft = h
SELECT CASE Diff
CASE DifHard
Target(n%).Hitsleft = Target(n%).Hitsleft + 4
Target(n%).Score = Target(n%).Hitsleft * 100
CASE DifMed
Target(n%).Hitsleft = Target(n%).Hitsleft = 2
Target(n%).Score = Target(n%).Hitsleft * 100
CASE DifEasy
Target(n%).Score = Target(n%).Hitsleft * 100
END SELECT
Target(n%).SpecialBonus = 0
IF s = 1 THEN
Target(n%).Hitsleft = 1
Target(n%).SpecialBonus = 1
END IF
IF s = 2 THEN
Target(n%).Hitsleft = 2
Target(n%).SpecialBonus = 2
END IF
IF s = 3 THEN
Target(n%).Hitsleft = 7
Target(n%).SpecialBonus = 3
END IF

END SUB





SUB DestroyLaser (n%)
IF Laser(n%).Exploding <> 0 THEN Score& = Score& + Laser(n%).Score
Laser(n%).x = Laser(Lasers).x
Laser(n%).y = Laser(Lasers).y
Laser(n%).Hitsleft = Laser(Lasers).Hitsleft
Laser(n%).Exploding = Laser(Lasers).Exploding
Laser(n%).Charging = Laser(Lasers).Charging
Laser(n%).Score = Laser(Lasers).Score
Laser(n%).Hurts = Laser(Lasers).Hurts
Laser(n%).ChargeUp = Laser(Lasers).ChargeUp

Lasers = Lasers - 1
END SUB

SUB DestroyTarget (n%)
IF Target(n%).Exploding <> 0 THEN Score& = Score& + Target(n%).Score
Target(n%).x = Target(Targets).x
Target(n%).y = Target(Targets).y
Target(n%).Hitsleft = Target(Targets).Hitsleft
Target(n%).Exploding = Target(Targets).Exploding
Target(n%).SpecialBonus = Target(Targets).SpecialBonus
Target(n%).Score = Target(Targets).Score
Targets = Targets - 1
END SUB

SUB DoDeadShip
DIM Explosion(32 * 32)
DIM Explosionx(200)
DIM Explosiony(200)
DQBclearLayer 0
DQBclearLayer 1
DQBclearLayer 2
a = DQBloadImage(2, 0, 0, FPath$ + "Ship.bmp", Pal, w, h)
DQBsetPal Pal
DQBcopyLayer 2, 0
DQBsettransput
FOR n = 1 TO 100: FOR m = 1 TO 32000: NEXT: NEXT
FOR n = 1 TO 200
Explosionx(n) = INT(RND * 320)
Explosiony(n) = INT(RND * 200)
NEXT
DQBplaySound 4, 2, 11025, ONCE
DQBboxf 0, 0, 0, 320, 200, 15
FOR n = 1 TO 7
DQBclearLayer 3
eX = (n - 1) * 32
DQBget 6, eX, 0, eX + 31, 45, VARSEG(Explosion(0)), VARPTR(Explosion(0))
FOR m = 1 TO 200
DQBput 3, Explosionx(m) - 16, Explosiony(m) - 20, VARSEG(Explosion(0)), VARPTR(Explosion(0))
NEXT
DQBcopyLayer 2, 1
DQBcopyTransLayer 3, 1
DQBcopyLayer 1, 0
NEXT
a = DQBloadImage(2, 0, 0, FPath$ + "Shipd.bmp", Pal, w, h)
DQBpalOff
DQBsetSolidPut
DQBcopyLayer 2, 0
DQBsetPal Pal
DO
IF DQBmouseLB = -1 THEN s = 1
IF DQBmouseRB = -1 THEN s = 1
IF INKEY$ <> "" THEN s = 1
LOOP UNTIL s = 1
DoScoreBoard
END SUB

SUB DoFile
IF FilePause > 0 THEN
FilePauseSoFar = FilePauseSoFar + 1
IF FilePauseSoFar = FilePause THEN
FilePause = 0
FilePauseSoFar = 0
END IF
GOTO OutOfFile:
END IF
IF ReadingFile = 1 THEN
IF (EOF(1)) = -1 THEN CLOSE #1: ReadingFile = 0: GOTO OutOfFile:
INPUT #1, a$
INPUT #1, b
a$ = UCASE$(a$)
SELECT CASE a$
CASE "MOVE"
Moving = b
CASE "NEWTARGET"
INPUT #1, c
INPUT #1, d
SELECT CASE Moving
CASE GoLeft
AddTarget -9, b, c, d
CASE GoRight
AddTarget 329, b, c, d
CASE GoUp
AddTarget b, -9, c, d
CASE GoDown
AddTarget b, 209, c, d
END SELECT
CASE "NEWLASER"
INPUT #1, c
SELECT CASE Moving
CASE GoLeft
AddLaser -9, b, c
CASE GoRight
AddLaser 329, b, c
CASE GoUp
AddLaser b, -9, c
CASE GoDown
AddLaser b, 209, c
END SELECT
CASE "PAUSE"
FilePause = b
CASE "WRITE"
INPUT #1, c$
FOR n = 1 TO LEN(c$)
IF MID$(c$, n, 1) = "_" THEN MID$(c$, n, 1) = " "
NEXT
Text$ = c$
TextTime = b
CASE "END"
ReadingFile = 0
CLOSE #1
END SELECT
END IF
OutOfFile:

IF ReadingFile = 0 AND Targets = 0 THEN Level = Level + 1: Vhange = 1: EXIT SUB

END SUB

SUB DoFPS
IF DebugOn = 1 THEN
FPS = FPS + 1
Print3D 1, "FPS:" + STR$(LFps), 4, 190
IF LastTime$ <> TIME$ THEN
LastTime$ = TIME$
LFps = FPS
FPS = 0
END IF
Print3D 1, "TGS:" + STR$(Targets + Lasers), 250, 190
END IF
END SUB

SUB DoHealth
IF Health > SHouldHealth THEN Health = Health - 10
IF Health < SHouldHealth THEN Health = Health + 10
END SUB

SUB DoLasers
IF Lasers > 0 THEN
FOR n% = 1 TO Lasers
SELECT CASE Moving
CASE GoLeft
Laser(n%).x = Laser(n%).x + 1
CASE GoRight
Laser(n%).x = Laser(n%).x - 1
CASE GoUp
Laser(n%).y = Laser(n%).y + 1
CASE GoDown
Laser(n%).y = Laser(n%).y - 1
END SELECT
IF Laser(n%).x < -10 THEN DestroyLaser n%
IF Laser(n%).x > 330 THEN DestroyLaser n%
IF Laser(n%).y < -10 THEN DestroyLaser n%
IF Laser(n%).y > 210 THEN DestroyLaser n%
IF Laser(n%).Exploding > 0 AND Laser(n%).Exploding < 8 THEN Laser(n%).Exploding = Laser(n%).Exploding + 1
IF Laser(n%).Exploding = 8 THEN DestroyLaser (n%)
Laser(n%).Charging = Laser(n%).Charging + 1
IF Laser(n%).Charging >= Laser(n%).ChargeUp THEN Laser(n%).Charging = 0: SHouldHealth = SHouldHealth - Laser(n%).Hurts
IF Health <= 0 THEN ErrorReport -1, "Nothing"

IF Laser(n%).Charging > Laser(n%).ChargeUp - 3 AND Laser(n%).ChargeUp = 64 THEN
cl = 4
IF Laser(n%).Hurts = 300 THEN cl = 1
FOR k% = (Laser(n%).Charging - 60) * 75 - 75 TO (Laser(n%).Charging - 60) * 75 - 20
DQBellipse 1, Laser(n%).x, Laser(n%).y, k%, k%, cl
NEXT
END IF
IF Laser(n%).Charging > Laser(n%).ChargeUp - 10 AND Laser(n%).ChargeUp = 20 THEN
FOR k% = Laser(n%).Charging * 20 TO Laser(n%).Charging * 22
DQBellipse 1, Laser(n%).x, Laser(n%).y, k% - 50, k% - 50, 10
NEXT
END IF


NEXT
END IF
END SUB

SUB DoMouse

IF Gun = 1 THEN
IF LastLB = 1 AND DQBmouseLB = 0 THEN LastLB = 0
IF LastLB <> 0 THEN GOTO Skipitall
IF DQBmouseLB = -1 THEN DQBplaySound 1, 1, 22050, ONCE
END IF
IF DQBmouseLB = -1 THEN
IF Gun = 3 THEN
DQBplaySound 4, 2, 11025, ONCE
ABExp = 1
FOR n = 1 TO Targets
Target(n).Exploding = 1
NEXT
FOR n = 1 TO Lasers
SELECT CASE RND
CASE IS < .5
Laser(n).Exploding = 1
CASE IS > .5
Laser(n).Hitsleft = 1
END SELECT
NEXT

Gun = 1
END IF
IF Gun = 2 THEN
'DQBplaySound 5, 2, 11025, ONCE
Bullets = Bullets - 1
IF Bullets = 0 THEN Gun = 1
IF Bullets / 2 = INT(Bullets / 2) THEN GOTO dont
DQBline 1, 2, 179, DQBmouseX, DQBmouseY, 14
DQBline 1, 1, 179, DQBmouseX, DQBmouseY, 14
DQBline 1, 0, 179, DQBmouseX, DQBmouseY, 14
DQBline 1, 317, 179, DQBmouseX, DQBmouseY, 14
DQBline 1, 318, 179, DQBmouseX, DQBmouseY, 14
DQBline 1, 319, 179, DQBmouseX, DQBmouseY, 14
DQBline 1, 2, 0, DQBmouseX, DQBmouseY, 14
DQBline 1, 1, 0, DQBmouseX, DQBmouseY, 14
DQBline 1, 0, 0, DQBmouseX, DQBmouseY, 14
DQBline 1, 317, 0, DQBmouseX, DQBmouseY, 14
DQBline 1, 318, 0, DQBmouseX, DQBmouseY, 14
DQBline 1, 319, 0, DQBmouseX, DQBmouseY, 14
GOTO dont
END IF
DQBline 1, 2, 179, DQBmouseX, DQBmouseY, 4
DQBline 1, 1, 179, DQBmouseX, DQBmouseY, 12
DQBline 1, 0, 179, DQBmouseX, DQBmouseY, 4
DQBline 1, 317, 179, DQBmouseX, DQBmouseY, 4
DQBline 1, 318, 179, DQBmouseX, DQBmouseY, 12
DQBline 1, 319, 179, DQBmouseX, DQBmouseY, 4
DQBline 1, 2, 0, DQBmouseX, DQBmouseY, 4
DQBline 1, 1, 0, DQBmouseX, DQBmouseY, 12
DQBline 1, 0, 0, DQBmouseX, DQBmouseY, 4
DQBline 1, 317, 0, DQBmouseX, DQBmouseY, 4
DQBline 1, 318, 0, DQBmouseX, DQBmouseY, 12
DQBline 1, 319, 0, DQBmouseX, DQBmouseY, 4
dont:
a = DQBpoint(4, DQBmouseX, DQBmouseY)

IF a <> 0 THEN
IF a < 250 THEN
Target(a).Hitsleft = Target(a).Hitsleft - 1
IF Target(a).Exploding = 0 AND Target(a).Hitsleft = 0 THEN Target(a).Exploding = 1: DQBplaySound 3, 2, 22050, ONCE
END IF

IF a >= 250 THEN
a = a - 250
Laser(a).Hitsleft = Laser(a).Hitsleft - 1
IF Laser(a).Exploding = 0 AND Laser(a).Hitsleft = 0 THEN Laser(a).Exploding = 1: DQBplaySound 3, 2, 22050, ONCE
END IF

END IF
  
LastLB = 1
END IF
Skipitall:

END SUB

SUB DoScoreBoard
DQBgetPal TMPPAL
FuzzPal
DQBclearLayer 0
DQBclearLayer 1
DQBclearLayer 2
DIM ScoreName$(10)
DIM ScoreNum&(10)

CLOSE
OPEN FPath$ + "Scores.dat" FOR INPUT AS #1
FOR n = 1 TO 10
INPUT #1, ScoreName$(n)
INPUT #1, ScoreNum&(n)
NEXT
CLOSE

FOR n = 1 TO 10
IF Score& >= ScoreNum&(n) THEN
FOR m = 10 TO n STEP -1
ScoreName$(m) = ScoreName$(m - 1)
ScoreNum&(m) = ScoreNum&(m - 1)
NEXT
ScoreNum&(n) = Score&
'----------------------------------------------------------
Print3D 2, "N E W   H I G H   S C O R E !", 40, 10
Print3D 2, "   Please Enter Your Name:   ", 40, 40
DO
a$ = INKEY$
DrawSpotLight 1
Print3D 1, Typ$, 160 - ((LEN(Typ$) / 2) * 7.5), 96
DQBcopyTransLayer 2, 1
DQBcopyLayer 1, 0
SELECT CASE a$
CASE CHR$(8)
IF Typ$ > "" THEN Typ$ = LEFT$(Typ$, LEN(Typ$) - 1)
CASE CHR$(13)
GOTO PutInTheName
CASE CHR$(27)
Typ$ = "Someone"
GOTO PutInTheName
CASE ""
CASE ELSE
IF LEN(Typ$) < 15 THEN Typ$ = Typ$ + a$
END SELECT

LOOP
PutInTheName:
DQBclearLayer 0
DQBclearLayer 1
DQBclearLayer 2
'----------------------------------------------------------
ScoreName$(n) = Typ$
GOTO GotAScore
END IF
NEXT
GotAScore:
FOR n = 1 TO 10
Print3D 2, ScoreName$(n), 60, n * 14 + 20
Print3D 2, STR$(ScoreNum&(n)), 190, n * 14 + 20
NEXT

DO
DrawSpotLight 1
DQBcopyTransLayer 2, 1
DQBcopyLayer 1, 0
LOOP UNTIL INKEY$ <> ""
DQBfadeIn NULLPAL
DQBclearLayer 0
DQBsetPal TMPPAL

OPEN FPath$ + "Scores.dat" FOR OUTPUT AS #1
FOR n = 1 TO 10
PRINT #1, ScoreName$(n)
PRINT #1, ScoreNum&(n)
NEXT
CLOSE

END SUB

SUB DoTargets
DQBfadeStepIn Pal
IF Targets > 0 THEN
FOR n% = 1 TO Targets
SELECT CASE Moving
CASE GoLeft
Target(n%).x = Target(n%).x + 1
CASE GoRight
Target(n%).x = Target(n%).x - 1
CASE GoUp
Target(n%).y = Target(n%).y + 1
CASE GoDown
Target(n%).y = Target(n%).y - 1
END SELECT
IF Target(n%).x < -10 THEN DestroyTarget n%
IF Target(n%).x > 330 THEN DestroyTarget n%
IF Target(n%).y < -10 THEN DestroyTarget n%
IF Target(n%).y > 210 THEN DestroyTarget n%

IF Target(n%).Exploding = 7 THEN
IF Target(n%).SpecialBonus = 1 THEN
Gun = 2
DQBplaySound 2, 1, 22050, ONCE
Bullets = MGBullets
END IF
IF Target(n%).SpecialBonus = 2 THEN
Gun = 3
END IF
IF Target(n%).SpecialBonus = 3 THEN
SHouldHealth = SHouldHealth + 500
IF SHouldHealth > MaxHealth THEN SHouldHealth = MaxHealth
END IF
DestroyTarget n%
END IF

IF Target(n%).Exploding > 0 AND Target(n%).Exploding < 12 THEN Target(n%).Exploding = Target(n%).Exploding + 1
NEXT
END IF
END SUB

SUB DrawLasers
DIM Explosion(32 * 45)
IF Lasers > 0 THEN
'DQBclearLayer 4
FOR n% = 1 TO Lasers
a = Laser(n%).Exploding
IF a% <> 0 AND a% < 8 THEN
DQBsettransput
eX = (a% - 1) * 32
DQBget 6, eX, 0, eX + 31, 45, VARSEG(Explosion(0)), VARPTR(Explosion(0))
DQBput 1, Laser(n%).x - 16, Laser(n%).y - 20, VARSEG(Explosion(0)), VARPTR(Explosion(0))
DQBsetSolidPut
GOTO NextLaser:
END IF



DQBellipse 1, Laser(n%).x - 1, Laser(n%).y, 10, 10, 15
DQBellipse 1, Laser(n%).x + 2, Laser(n%).y, 10, 10, 8

FOR m% = 1 TO 10
DQBellipse 4, Laser(n%).x, Laser(n).y, m%, m%, n% + 250
DQBellipse 4, Laser(n%).x + 1, Laser(n%).y, m%, m%, n% + 250
IF m% < 6 THEN
SELECT CASE Laser(n%).Hurts
CASE 100
DQBellipse 1, Laser(n%).x, Laser(n%).y, m%, m%, LaserChargeCol(Laser(n%).Charging)
DQBellipse 1, Laser(n%).x + 1, Laser(n%).y, m%, m%, LaserChargeCol(Laser(n%).Charging)
CASE 300
DQBellipse 1, Laser(n%).x, Laser(n%).y, m%, m%, LaserChargeColBlue(Laser(n%).Charging)
DQBellipse 1, Laser(n%).x + 1, Laser(n%).y, m%, m%, LaserChargeColBlue(Laser(n%).Charging)
CASE 30
DQBellipse 1, Laser(n%).x, Laser(n%).y, m%, m%, LaserChargeColGreen(Laser(n%).Charging)
DQBellipse 1, Laser(n%).x + 1, Laser(n%).y, m%, m%, LaserChargeColGreen(Laser(n%).Charging)
END SELECT
END IF

IF m% = 6 THEN
DQBellipse 1, Laser(n%).x, Laser(n%).y, m%, m%, 12
DQBellipse 1, Laser(n%).x + 1, Laser(n%).y, m%, m%, 4
END IF
IF m% > 6 THEN
DQBellipse 1, Laser(n%).x, Laser(n%).y, m%, m%, 7
DQBellipse 1, Laser(n%).x + 1, Laser(n%).y, m%, m%, 7
END IF
NEXT




NextLaser:
NEXT
END IF
END SUB

SUB DrawMouse
CursorCol = CursorCol + TargetColDir
IF CursorCol = 30 THEN TargetColDir = -1
IF CursorCol = 16 THEN TargetColDir = 1
MouseX = DQBmouseX - 8
MouseY = DQBmouseY - 8
DQBline 1, MouseX, MouseY, MouseX, MouseY + 4, CursorCol
DQBline 1, MouseX, MouseY, MouseX + 4, MouseY, CursorCol

DQBline 1, MouseX + 16, MouseY, MouseX + 16, MouseY + 4, CursorCol
DQBline 1, MouseX + 16, MouseY, MouseX + 12, MouseY, CursorCol
            
DQBline 1, MouseX, MouseY + 16, MouseX, MouseY + 12, CursorCol
DQBline 1, MouseX, MouseY + 16, MouseX + 4, MouseY + 16, CursorCol

DQBline 1, MouseX + 16, MouseY + 16, MouseX + 16, MouseY + 12, CursorCol
DQBline 1, MouseX + 12, MouseY + 16, MouseX + 16, MouseY + 16, CursorCol

END SUB

SUB DrawOther
b$ = LTRIM$(RTRIM$(STR$(Score&)))
b = LEN(b$)
bl = 316 - (b * 8)
SELECT CASE Gun
CASE 1
Print3D 1, "Laser", 4, 4
CASE 2
Print3D 1, "Machine Gun", 4, 4
DQBboxf 1, 4, 14, 5 + MGBullets, 18, 0
DQBboxf 1, 5, 15, 4 + Bullets, 17, 45 - (Bullets / 12)
CASE 3
Print3D 1, "Missile", 4, 4
END SELECT
Print3D 1, b$, bl, 4
IF ABExp > 0 THEN
ABExp = ABExp + 1
IF ABExp = 5 THEN ABExp = 0
IF ABExp / 2 = INT(ABExp / 2) THEN DQBboxf 1, 0, 0, 320, 200, 27
END IF
Print3D 1, "Shields", 4, 188
DQBboxf 1, 4, 186 - 6, 5 + MaxHealth / 10, 186 - 2, 0
DQBboxf 1, 5, 186 - 5, 4 + Health / 10, 186 - 3, 45 - (Health / 120)
IF TextTime <> 0 THEN
TextTime = TextTime - 1
Print3D 1, Text$, 160 - ((LEN(Text$) / 2) * 8), 96
END IF
END SUB

SUB DrawPlace
DQBcopyLayer 5, 1
DQBcopyTransLayer 2, 1
SELECT CASE Moving
CASE GoLeft
ScrollLeft
CASE GoUp
ScrollUp
CASE GoRight
ScrollRight
CASE GoDown
ScrollDown
END SELECT


END SUB

SUB DrawSpotLight (l)
FOR x% = 0 TO 320
a% = 255 - INT(RND * 31)
DQBline l, SpotX%, SpotY%, x%, 0, a%
DQBline l, SpotX%, SpotY%, x%, 200, a%
NEXT
FOR y% = 0 TO 200
a% = 255 - INT(RND * 31) + 1
DQBline l, SpotX%, SpotY%, 0, y%, a%
DQBline l, SpotX%, SpotY%, 320, y%, a%
NEXT
SpotX% = SpotX% + Spotxa
SpotY% = SpotY% + Spotya
IF SpotX% >= 320 THEN Spotxa = -4
IF SpotX% <= 0 THEN Spotxa = 4
IF SpotY% >= 200 THEN Spotya = -4
IF SpotY% <= 0 THEN Spotya = 4
END SUB

SUB DrawTargets
DIM Explosion(32 * 45)
IF Targets > 0 THEN
DQBclearLayer 4
FOR n% = 1 TO Targets
a = Target(n%).Exploding
IF a% <> 0 AND a% < 8 THEN
DQBsettransput
eX = (a% - 1) * 32
DQBget 6, eX, 0, eX + 31, 45, VARSEG(Explosion(0)), VARPTR(Explosion(0))
DQBput 1, Target(n%).x - 16, Target(n%).y - 20, VARSEG(Explosion(0)), VARPTR(Explosion(0))
DQBsetSolidPut
GOTO NextTarget:
END IF
FOR m% = 0 TO 10
IF a = 0 THEN DQBellipse 4, Target(n%).x, Target(n).y, m%, m%, n%: DQBellipse 4, Target(n%).x + 1, Target(n%).y, m%, m%, n%
SELECT CASE Target(n%).SpecialBonus
CASE 0
DQBellipse 1, Target(n%).x, Target(n%).y, m%, m%, Target(n%).Hitsleft + 8
DQBellipse 1, Target(n%).x + 1, Target(n%).y, m%, m%, Target(n%).Hitsleft
CASE 1
d = INT(RND * 7)
d = Target(n%).Hitsleft
DQBellipse 1, Target(n%).x, Target(n%).y, m%, m% / 2, d + 8
DQBellipse 1, Target(n%).x + 1, Target(n%).y, m%, m% / 2, d
DQBellipse 1, Target(n%).x + 1, Target(n%).y + 1, m% / 2, m%, d
DQBellipse 1, Target(n%).x, Target(n%).y + 1, m% / 2, m%, d + 8
CASE 2, 3
d = INT(RND * 7)
d = Target(n%).Hitsleft
DQBellipse 1, Target(n%).x, Target(n%).y, m% / 2, m%, d + 8
DQBellipse 1, Target(n%).x + 1, Target(n%).y, m% / 2, m%, d
DQBellipse 1, Target(n%).x + 1, Target(n%).y + 1, m%, m% / 2, d
DQBellipse 1, Target(n%).x, Target(n%).y + 1, m%, m% / 2, d + 8
END SELECT
NEXT
NextTarget:
NEXT
END IF
END SUB

SUB ErrorReport (a, a$)
IF a = -1 THEN DoDeadShip: DQBclose: END
DQBinitText
DQBclose
CLS
COLOR 12, 1
PRINT "   E R R O R !                                                        LASER v1 "
PRINT
COLOR 7, 0
SELECT CASE a
CASE 1
COLOR 15
PRINT "Error whilst initializing DirectQB."
COLOR 7
PRINT "    > You are possibly out of memory"
erq$ = "INIT_DQB"
CASE 4
PRINT "Error loading Digital Font."
PRINT "    > Check that the file HITECH.FNT exists in game directory"
erq$ = "INIT_FNT"
CASE 5
COLOR 15
PRINT "Error whilst loading backgound image."
COLOR 7
PRINT "    > Check that none of the files have accidentally be deleted"
PRINT "    > Check to DirectQB message below"
erq$ = "INIT_BMP"
CASE ELSE
PRINT "UNKNOWN ERROR! PLEASE E-MAIL THE DQB ERROR BELOW TO ME!"
erq$ = "ERR_UNK"
END SELECT
PRINT
COLOR 15
PRINT "DirectQB Error Message:"
COLOR 7
PRINT "    > " + a$
PRINT
COLOR 9
PRINT " If this problem persists, e-mail:"
COLOR 15
PRINT "                 allsorts@kebele46.freeserve.co.uk"
COLOR 9
PRINT " Quoting " + erq$ + ", and the DirectQB error"
END
END SUB

SUB FuzzPal
FOR F% = 255 - 31 TO 255
   OUT &H3C8, F%
   a = INT(RND * 16)
   OUT &H3C9, 0
   OUT &H3C9, 0
   OUT &H3C9, a
NEXT F%
END SUB

SUB Initialize
DQBclose
SoundWorks = 1
'FPath$ = "D:\games\kill\"
Level = 0
a = DQBinit(6, 5, 0)
IF a <> 0 THEN ErrorReport 1, DQBerror$
DQBinitVGA
a = DQBinstallSB(FALSE, 2, 22050, AUTO, AUTO, AUTO)
IF a <> 0 THEN SoundWorks = 0
IF SoundWorks = 1 THEN SoundDone = DQBloadSound(1, "D:\games\kill\Laser.wav"): IF SoundDone <> 0 THEN SoundWorks = 0
IF SoundWorks = 1 THEN SoundDone = DQBloadSound(2, "D:\games\kill\GetMG.wav"): IF SoundDone <> 0 THEN SoundWorks = 0
IF SoundWorks = 1 THEN SoundDone = DQBloadSound(3, "D:\games\kill\Expl.wav"): IF SoundDone <> 0 THEN SoundWorks = 0
IF SoundWorks = 1 THEN SoundDone = DQBloadSound(4, "D:\games\kill\ABomb.wav"): IF SoundDone <> 0 THEN SoundWorks = 0
'IF SoundWorks = 1 THEN SoundDone = DQBloadSound(5, "D:\games\kill\mgun.wav"): IF SoundDone <> 0 THEN SoundWorks=0
FOR n% = 1 TO 150
m = n%
IF m > 60 THEN m = 63
LaserChargeCol(n%) = DQBfindCol(m, 0, 0)
LaserChargeColBlue(n%) = DQBfindCol(0, 0, m)
LaserChargeColGreen(n%) = DQBfindCol(0, m, 0)
NEXT

a = DQBloadFont(FPath$ + "Hitech.fnt")
IF a <> 0 THEN ErrorReport 4, DQBerror$
DQBgetPal Pal
DQBpalOff
MouseX = 152
MouseY = 92
DQBsetSolidPut
a = DQBloadImage(5, 0, 0, FPath$ + "clouds.bmp", Pal, w, h)
IF a <> 0 THEN ErrorReport 5, DQBerror$
a = DQBloadImage(6, 0, 0, FPath$ + "exp.bmp", Pal, w, h)
IF a <> 0 THEN ErrorReport 5, DQBerror$
Gun = 1
Diff = DifEasy
ReadingFile = 1
TargetColDir = 1
CursorCol = 16
SELECT CASE Diff
CASE 1
MGBullets = 100
CASE 2
MGBullets = 75
CASE 3
MGBullets = 50
END SELECT
Spotxa% = 4
Spotya% = 4
DQBsetPal Pal
END SUB

SUB InitTargets
Targets = 0
IF DemoMode = 1 AND Level = 6 THEN YouWin
IF DemoMode = 0 AND Level = 6 THEN YouWin
ABExp = 0
LevelStart Level
a = DQBloadImage(2, 0, 0, FPath$ + "L" + LTRIM$(RTRIM$(STR$(Level))) + "back.bmp", Pal$, w, h)
OPEN FPath$ + "L" + LTRIM$(RTRIM$(STR$(Level))) + ".LVL" FOR INPUT AS #1
ReadingFile = 1
a$ = TIME$
DO
LOOP UNTIL TIME$ <> a$
SELECT CASE Diff
CASE 1
MaxHealth = 1000
Health = 1000
CASE 2
MaxHealth = 750
Health = 750
CASE 3
MaxHealth = 500
Health = 500
END SELECT
SHouldHealth = MaxHealth

END SUB

SUB LevelStart (d)
DQBfadeIn NULLPAL
l = d
DIM StarX(320)
DIM StarY(320)
DQBsetPal NULLPAL
DQBclearLayer 1
DQBclearLayer 2
IF l >= 0 THEN o = DQBloadImage(2, 0, 0, FPath$ + "L" + LTRIM$(RTRIM$(STR$(l))) + "Title.bmp", TMPPAL, w, h)
IF l = -1 THEN o = DQBloadImage(2, 0, 0, FPath$ + "Presents.bmp", TMPPAL, w, h)
IF l = -2 THEN o = DQBloadImage(2, 0, 0, FPath$ + "Sd.bmp", TMPPAL, w, h)
fd = -63
RANDOMIZE TIMER
FOR n = 1 TO 320
StarX(n) = INT(RND * 320)
StarY(n) = INT(RND * 200)
NEXT
wht = DQBfindCol(63, 63, 63)
DO
DQBclearLayer 3
FOR n = 1 TO 320
DQBpset 3, StarX(n), StarY(n), wht
StarX(n) = StarX(n) - 1
IF StarX(n) <= 0 THEN StarX(n) = 320
NEXT
IF fd = 0 THEN DQBfadeStepIn TMPPAL
DQBcopyLayer 3, 1
DQBcopyTransLayer 2, 1
DQBcopyLayer 1, 0
IF fd = 0 AND INKEY$ <> "" THEN fd = 1
IF fd = 0 AND DQBmouseRB = -1 THEN fd = 1
IF fd = 0 AND DQBmouseLB = -1 THEN fd = 1
IF fd > 0 THEN DQBfadeStepIn NULLPAL: fd = fd + 1
IF fd < 0 THEN DQBfadeStepIn TMPPAL: fd = fd + 1
IF fd = 0 THEN
IF d = -2 OR d = -1 THEN
IF tm = 100 THEN fd = 1
END IF
END IF
tm = tm + 1
LOOP UNTIL fd = 63

l = d
END SUB

SUB Menu
LevelStart -1
'LevelStart -2
IF DemoMode = 0 THEN a = DQBloadImage(1, 0, 0, FPath$ + "Title.bmp", TMPPAL, w, h)
IF DemoMode = 1 THEN a = DQBloadImage(1, 0, 0, FPath$ + "TitleD.bmp", TMPPAL, w, h)
DQBcopyLayer 1, 0
DQBfadeIn TMPPAL
SLEEP
DQBfadeIn NULLPAL
END SUB

SUB Print3D (l, t$, x, y)
DQBprint l, t$, x - 1, y - 1, 0
DQBprint l, t$, x - 1, y + 1, 0
DQBprint l, t$, x + 1, y - 1, 0
DQBprint l, t$, x + 1, y + 1, 0
DQBprint l, t$, x, y, 15
END SUB

SUB ScrollDown
DIM ScrollGrab(320 * 5)
DQBget 2, 0, 0, 319, 1, VARSEG(ScrollGrab(0)), VARPTR(ScrollGrab(0))
DQBscroll 2, 0, -1
DQBput 2, 0, 199, VARSEG(ScrollGrab(0)), VARPTR(ScrollGrab(0))

END SUB

SUB ScrollLeft
DIM ScrollGrab(320 * 8)
DQBget 2, 318, 0, 319, 199, VARSEG(ScrollGrab(0)), VARPTR(ScrollGrab(0))
DQBscroll 2, 1, 0
DQBput 2, 0, 0, VARSEG(ScrollGrab(0)), VARPTR(ScrollGrab(0))

END SUB

SUB ScrollRight
DIM ScrollGrab(320 * 5)
DQBget 2, 0, 0, 1, 199, VARSEG(ScrollGrab(0)), VARPTR(ScrollGrab(0))
DQBscroll 2, -1, 0
DQBput 2, 319, 0, VARSEG(ScrollGrab(0)), VARPTR(ScrollGrab(0))

END SUB

SUB ScrollUp
DIM ScrollGrab(320 * 5)
DQBget 2, 0, 198, 319, 199, VARSEG(ScrollGrab(0)), VARPTR(ScrollGrab(0))
DQBscroll 2, 0, 1
DQBput 2, 0, 0, VARSEG(ScrollGrab(0)), VARPTR(ScrollGrab(0))
END SUB

SUB YouWin
DoScoreBoard
a = DQBloadImage(1, 0, 0, FPath$ + "YouWin.bmp", Pal$, w, h)
IF a <> 0 THEN SCREEN 13: PRINT a: SLEEP: END
DQBcopyLayer 1, 0
SLEEP

DQBclose
END
END SUB

