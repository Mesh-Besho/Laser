DECLARE SUB Initialize ()
DECLARE SUB DrawBeams (x%, y%, t%, charging%)
'$INCLUDE: 'DirectQB.BI'

Initialize
DO                                              '------ MAIN LOOP -------'

DIM x, y, lcharging

a$ = INKEY$

IF a$ = "q" OR a$ = "Q" THEN
y = y - 60
END IF

IF a$ = "a" OR a$ = "A" THEN
y = y + 60
END IF

IF a$ = "o" OR a$ = "O" THEN
x = x - 60
END IF

IF a$ = "p" OR a$ = "P" THEN
x = x + 60
END IF

IF a$ = "w" OR a$ = "W" THEN
lcharging = lcharging + 1
END IF

IF a$ = "s" OR a$ = "S" THEN
lcharging = lcharging - 1
END IF

DQBclearLayer 1
DrawBeams x, y, 3, lcharging
DQBcopyLayer 1, 0

LOOP UNTIL a$ = CHR$(27)

DQBclose
END

REM $DYNAMIC
SUB DrawBeams (x, y, t, charging)

chargeup = 0
cl = 0

IF t = 1 THEN
chargeup = 64
cl = 4
END IF

IF t = 2 THEN
chargeup = 64
cl = 1
END IF

IF t = 3 THEN
chargeup = 20
cl = 10
END IF

IF t = 1 OR t = 2 THEN
IF charging > chargeup - 3 THEN

IF charging > chargeup THEN charging = chargeup

FOR k% = (charging - 60) * 75 - 75 TO (charging - 60) * 75 - 20
DQBellipse 1, x, y, k%, k%, cl
NEXT
END IF
END IF

IF t = 3 THEN
IF charging > chargeup THEN charging = chargeup

IF charging > chargeup - 10 THEN
FOR k% = charging * 20 TO charging * 22
DQBellipse 1, x, y, k% - 50, k% - 50, 10
NEXT
END IF
END IF

END SUB

SUB Initialize
DQBclose
FPath$ = "c:\qb45\till\"

a = DQBinit(6, 5, 0)
DQBinitVGA

FOR n% = 1 TO 150
m = n%
IF m > 60 THEN m = 63
'LaserChargeCol(n%) = DQBfindCol(m, 0, 0)
'LaserChargeColBlue(n%) = DQBfindCol(0, 0, m)
'LaserChargeColGreen(n%) = DQBfindCol(0, m, 0)
NEXT

'DQBloadFont (FPath$ + "Hitech.fnt")
END SUB

SUB Print3D (l, t$, x, y)
DQBprint l, t$, x - 1, y - 1, 0
DQBprint l, t$, x - 1, y + 1, 0
DQBprint l, t$, x + 1, y - 1, 0
DQBprint l, t$, x + 1, y + 1, 0
DQBprint l, t$, x, y, 15
END SUB

