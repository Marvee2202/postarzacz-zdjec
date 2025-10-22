; Projekt Jêzyki Asemblerowe Semestr 5 Rok 2024/25
; Temat: Postarzanie obrazu
; Autor: Marcin Wiertel

.code

; Procedura nak³adaj¹ca na obraz filtr sepii
; Koñcowa wartoœæ ka¿dej ze sk³adowych jest sum¹ odpowiednio przemno¿onych trzech sk³adowych piksela.
; Parametry i zak³adane typy/wartoœci:
; float[] factors: tablica z mno¿nikami kolorów sk³adowych zapewniaj¹cymi prawid³owe na³o¿enie filtru
; int strength(1-10): nasycenie filtru
; byte[] pixelArray: tablica wartoœci reprezentuj¹ca piksele, modyfikowana przez procedurê
; int pixels: £¹czna liczba pikseli do prxetworzenia
; int skip: Liczba pocz¹tkowyh pikseli do pominiêcia
MakeSepia proc

;Za³aduj mno¿niki nasycenia oraz przenikania kolorów
movups xmm0, [rcx]
movups xmm1, [rcx+16]
movups xmm2, [rcx+32]

movq xmm4, rdx
shufps xmm4, xmm4, 0
cvtdq2ps xmm4, xmm4 

;Wektor jedynek
mov rbx, 1
movq xmm3, rbx
shufps xmm3, xmm3, 0
cvtdq2ps xmm3, xmm3

;Mno¿enie przez wartoœæ nasycenia (1-10)
mulps xmm0, xmm4 ;wspó³czynnik os³abienia oryginalnych kolorów
mulps xmm1, xmm4 ;przenikanie 1
mulps xmm2, xmm4 ;przenikanie 2

subps xmm3, xmm0 ;koñcowy mno¿nik oryginalnego nasycenia

;Przygotuj maskê pshufb do rozdzielania dword na bajty
mov r10, 0ffffff02ffffff00h
mov r11, 0ffffff03ffffff01h
movq xmm9, r10
movq xmm10, r11
unpcklps xmm9, xmm10

;Przygotuj maskê pshufb pakuj¹c¹ najm³odsze bajty ka¿dego qword w rejestrze do najm³odszego qword
mov r10, 0ffffffff0c080400h
mov r11, 0ffffffffffffffffh
movq xmm10, r10
movq xmm11, r11
unpcklps xmm10, xmm11

;Wype³nij wektor maksymaln¹ mo¿liw¹ wartoœci¹ bajtu
mov r10, 0ffh
movq xmm5, r10
shufps xmm5,xmm5,0 ;powielenie
cvtdq2ps xmm5, xmm5

;Za³aduj liczbê pikseli do pominiêcia i sprawdŸ czy jest sens kontynuowaæ algorytm
mov rbx, [rsp+40]
cmp r9, rbx
jle _end ;WyjdŸ z metody je¿eli nie zosta³oby nic po pominiêciu

;Przeskocz zadan¹ liczbê pikseli
sub r9, rbx
mov rax, 4
mul rbx
add r8, rax

_loop:
cmp r9, 0
je _end

;£aduj piksel i rozdziel wartoœci poszczególnych kolorów do osobnych komórek wektora
movups xmm0, dword ptr [r8]
pshufb xmm0, xmm9

;Konwersja na zmiennoprzecinkowe
cvtdq2ps xmm0, xmm0

;Powiel i przesuñ sk³adowe tak, by przygotowaæ siê do otrzymania wektora sum r+g+b
movups xmm7, xmm0
shufps xmm7,xmm7, 78h ;argb->agbr
movups xmm4, xmm0
shufps xmm4, xmm4, 9ch ;argb->abrg

;Mno¿enie sk³adowych przez odpowiednie wspó³czynniki
mulps xmm0, xmm3
mulps xmm7, xmm1
mulps xmm4, xmm2

;Z³o¿enie wyników w koñcowy piksel
addps xmm0, xmm7
addps xmm0, xmm4
minps xmm0, xmm5

cvtps2dq xmm0, xmm0 ;Zamiana na sta³oprzecinkow¹
pshufb xmm0, xmm10 ;Pakowanie piksela do jednej komórki
movss dword ptr [r8], xmm0 ;Nadpisanie piksela

;Kolejny przebieg pêtli
add r8, 4
sub r9, 1
jmp _loop

_end:
ret
MakeSepia endp

; Procedura zaszumiaj¹ca obraz przez podmianê losowych pikseli
; Parametry i oczekiwane typy/wartoœci:
; int strength: procentowa szansa na podmianê piksela
; byte value: wartoœæ odcienia szaroœci podmienianego piksela
; byte[] pixelArray: tablica wartoœci reprezentuj¹ca piksele, modyfikowana przez procedurê
; byte[] chanceTable: tablica losowych wartoœci 1-100, porównywana z szans¹ na zmianê piksela
; int pixels: £¹czna liczba pikseli do prxetworzenia
; int skip: Liczba pocz¹tkowyh pikseli do pominiêcia
MakeGreyscaleNoise proc

;Przygotuj piksel szumu
mov r10, 255 ;bajt alfy - nie chcemy przezroczystego szumu
movq xmm1, rdx ;wartoœæ skali szaroœci
movq xmm0, r10
shufps xmm0, xmm1, 0 ;0,0,0,255 -> szaroœæ,szaroœæ,255,255
shufps xmm0, xmm0, 0fch ;szaroœæ,szaroœæ,255,255 -> szaroœæ,szaroœæ,szaroœæ,255

;Przygotuj maskê pshufb pakuj¹c¹ najm³odsze bajty ka¿dego qword w rejestrze do najm³odszego qword
mov r10, 0ffffffff0c080400h
mov r11, 0ffffffffffffffffh
movq xmm10, r10
movq xmm11, r11
unpcklps xmm10, xmm11

;Przygotuj maskê pshufb do rozdzielania dword na bajty
mov r10, 0ffffff02ffffff00h
mov r11, 0ffffff03ffffff01h
movq xmm11, r10
movq xmm12, r11
unpcklps xmm11, xmm12

;Powiel piksel szaroœci na ca³y wektor
pshufb xmm0, xmm10
shufps xmm0, xmm0, 0 

;Za³aduj wartoœci kontroluj¹ce powtórzenia pêtli
mov r10, qword ptr [rsp+40] ;pixels
mov rax, qword ptr [rsp+48] ;skip
cmp rax, r10
ja _end

;Przeskocz zadan¹ liczbê pikseli
mov rbx, 4
sub r10, rax
add r9, rax; przesuñ tablicê szumu - 1b/piksel
mul rbx
add r8, rax; przesuñ tablicê pikseli - 4b/piksel

;Wczytaj si³ê(procentow¹ szansê na zmianê piksela) i powiel na ca³y wektor
movq xmm15, rcx
shufps xmm15, xmm15, 0

;Przygotuj rejestr wype³niony jedynkami - przyda siê póŸniej do bitowej negacji za pomoc¹ xor
mov rbx, 0ffffffffffffffffh
movq xmm9, rbx
shufps xmm9, xmm9, 0

_loop:
cmp r10, 4
jl _finish

movups xmm1, xmm0 ;kopia wektora szaroœci, bêdzie póŸniej modyfikowana
movups xmm2, oword ptr [r8] ;wektor pikseli z obrazu
movd xmm14, dword ptr [r9] ;wektor rzutów koœci¹
pshufb xmm14, xmm11 ;wektor losowych wartoœci do generowania szumu

pcmpgtd xmm14, xmm15 ;maska wyboru pikseli do kopiowania, 1 = zachowaj oryginalny
movups xmm13, xmm14
pxor xmm13, xmm9 ;odwrócona maska, 1 = zachowaj szary piksel

pand xmm2, xmm14 ;wyzeruj piksele do zast¹pienia
pand xmm1, xmm13 ;wyzeruj piksele do zostawienia
paddd xmm2, xmm1 ;zazêbienie rejestrów
movups oword ptr [r8], xmm2 ;zapisz wektor pikseli

sub r10, 4
add r8, 16
add r9, 4
jmp _loop

;Je¿eli ³¹czna liczba pikseli nie by³a podzielna przez 4, poni¿sza pêtla przetworzy resztê
_finish:
cmp r10, 0
je _end

movzx r11, byte ptr [r9]
cmp r11, rcx
ja _continue

movd dword ptr [r8], xmm0 ;Za³aduj piksel szumu

_continue:
sub r10, 1
add r8, 4
add r9, 1
jmp _finish

_end:
ret
MakeGreyscaleNoise endp

end