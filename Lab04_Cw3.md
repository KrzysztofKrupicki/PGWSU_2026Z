# Ćw #3 - proca i wieża: mini-Angry Birds na fizyce 3D

## 7. Protokół testów

| # | Kroki | Oczekiwany wynik | Wynik |
|----|----|----|:--:|
| T1 | Start gry, odczekaj 3 s, `TEST / Czy scena śpi?` | wieża stoi, w konsoli brak pęknięć, `Scena śpi: True, celów: 3` | ❌ |
| T2 | Zaznacz klocki w Hierarchii i odczytaj *Mass* | `P0_Filar_L` 0,9 kg; `P1_Filar_L` 0,675 kg; `P2_Belka` 4,14 kg | ✅ |
| T3 | Kąt 20°, impuls 40, `TEST / Strzał` | w konsoli v0 = 13,3 m/s, pocisk leci dokładnie po linii aż do pierwszego zderzenia | ✅ |
| T4 | W prefabie `Pocisk` ustaw *Linear Damping* = 0,5 i strzel, potem przywróć 0 | pocisk spada wyraźnie przed końcem linii | ✅ |
| T5 | `TEST / Pęknij` na `P1_Filar_L` | szklane piętro się sypie, kamienny strop spada | ✅ |
| T6 | Strzał w szklany filar, potem ten sam impuls w kamienny filar | szkło pęka; kamień nie pęka | ✅ |
| T7 | Oddaj 3 strzały, potem Spacja jeszcze raz | 4. strzał: `Brak strzałów`; **jeden** komunikat WYGRANA/PRZEGRANA | ✅ |
| T8 | `TEST / Pęknij` na wszystkich trzech celach, bez strzelania | `WYGRANA! Gwiazdki: 3` | ✅ |
| T9 | Po ogłoszeniu wyniku: `TEST / Nowa runda` i strzał | nowa wieża, licznik strzałów od nowa, sędzia znów ogłasza wynik | ✅ |
| T10 | Przesuń cel w oknie Scene poza krawędź podłogi | `CEL TRAFIONY` po spadku poniżej y = -3, liczba celów maleje | ✅ |
| T11 | *Floors* = 6, `TEST / Nowa runda`, odczekaj 3 s | 6 pięter, 6 celów, wieża stoi (jak w T1) | ❌ |
| T12 | Po kroku 6 | *Fixed Timestep* = 0,02, `Szyba` wyłączona, *Max Shots* = 3 | ✅ |

**T1:** po zbudowaniu wieży cele same staczają się z wieży. Cele toczą się powoli, po ok. 8 s spadają z belek i pękają od uderzenia w ziemię jako `CEL TRAFIONY`, choć nikt nie strzelał.

**T11:** przy 6 piętrach po zbudowaniu się wieży lekko się trzęsie, po chwili cała wieża się niszczy.

Naprawione przez dodanie na końcu funkcji następującego kodu:
```csharp
// przekazanie pozycji i skali do PhysX
Physics.SyncTransforms();
// uśpienie wieży, aby cele sie nie stoczyly po stworzeniu
foreach (Rigidbody rb in GetComponentsInChildren<Rigidbody>())
{
    rb.Sleep();
}
```


### 6.1. Tunelowanie (pitch ≈ 2°, impuls 300 N·s, v0 = 100 m/s)

| Konfiguracja | Przewidywanie | Przeleciało (z 5) |
|----|----|:--:|
| szyba statyczna, pocisk *Discrete* | 5 | 5 |
| szyba statyczna, pocisk *Continuous* | 0 | 0 |
| szyba z `Rigidbody` (*Is Kinematic*), pocisk *Continuous* | 0 | 0 |
| szyba z `Rigidbody` (*Is Kinematic*), pocisk *Continuous Speculative* | 0 | 0 |

Pytanie: ile metrów pokonuje pocisk w jednym kroku fizyki (Δt = 0,02 s)? Porównaj to z grubością szyby i średnicą pocisku. Dlaczego w trybie Discrete część strzałów jednak trafia?

> 100 m/s * 0,02 s = 2 m\
> Grubość szyby: 0,05 m\
> Średnica pocisku: 0,6 * 0,5 * 2 = 0,6 m
> 
> Tryb Discrete sprawdza kolizje tylko w kolejnych krokach symulacji, czyli co 0,02 s. Kula pokonuje w tym czasie 2 m, strefa w której kolizja zostanie wykryta to 0,65 m. W moim teście każdy strzał przelatywał, ale szansa na trafienie w szybę to około 33% (0,65 / 2 = 0.33).
 
Po eksperymencie wyłącz obiekt Szyba i przywróć pociskowi tryb, który uznasz za właściwy (uzasadnij w sprawozdaniu).

> Wybrałem tryb Continuous Speculative. Pocisk jest najszybszym obiektem w scenie, a jego celem są klocki wieży, czyli obiekty z Rigidbody. Tryb Discrete przy dużych prędkościach przepuszcza pocisk przez cienkie obiekty. Tryb Continuous chroni przed tym tylko przy obiektach statycznych. 



### 6.2. Interpolacja

| Fixed Timestep | *Interpolate* pocisku | Obserwacja (płynność, opóźnienie) |
|----------------|-----------------------|-----------------------------------|
| 0,02 | None | ruch płynny |
| 0,1 | None | szarpanie, 10 fps |
| 0,1 | Interpolate | pocisk płynnie z opóżnieniem, reszta szarpie |
| 0,1 | Extrapolate | pocisk płynnie z wyprzedzeniem, reszta szarpie |


## Tetrada warstwowa

> W warstwie wbudowanej ustawiłem zasady i parametry: masę i wytrzymałość klocków, tarcie, liczbę strzałów i ustawienia fizyki pocisków. Nie zaprogramowałem, jak wieża ma się zawalić.
> W warstwie dynamicznej wyszło, że po trafieniu w szkłom ono pęka, a kamienne filary i belki spadają i rozbijają inne klocki pod sobą.