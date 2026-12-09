#include <iostream>
#include <cmath>
#include <iomanip>

using namespace std;

// 1. Definiția funcției matematice f(x)
double f(double x) {
    return x * x + 1;
}

// 2. Citirea și validarea datelor
void citeste_date(double &a, double &b, int &n) {
    do {
        cout << "Introduceti limita inferioara a: ";
        cin >> a;
        cout << "Introduceti limita superioara b: ";
        cin >> b;
        if (a >= b) {
            cout << "Eroare: trebuie sa avem a < b. Reincercati.\n";
        }
    } while (a >= b);

    do {
        cout << "Introduceti numarul de intervale n (n > 0): ";
        cin >> n;
        if (n <= 0) {
            cout << "Eroare: n trebuie sa fie strict pozitiv. Reincercati.\n";
        }
    } while (n <= 0);
}

// 3. Calculul integralei folosind regula compusă a trapezelor
double integrala_trapeze(double a, double b, int n) {
    double h = (b - a) / n;
    double suma = 0.0;

    // Calculăm suma f(x_i) pentru i = 1 până la n-1
    for (int i = 1; i < n; ++i) {
        double xi = a + i * h;
        suma += f(xi);
    }

    // Aplicăm formula finală: h/2 * [f(x0) + 2*suma + f(xn)]
    double rezultat = (h / 2.0) * (f(a) + 2.0 * suma + f(b));

    return rezultat;
}

// 4. Afișarea rezultatului
void afiseaza_rezultat(double a, double b, int n) {
    double rez = integrala_trapeze(a, b, n);
    cout << "n = " << setw(4) << n << " | ";
    cout << "Valoarea aproximativa a integralei: " << fixed << setprecision(6) << rez << "\n";
}

int main() {
    double a, b;
    int n;

    cout << "--- Integrare numerica (Regula Trapezelor) ---\n";

    // Citim datele de la utilizator
    citeste_date(a, b, n);

    cout << "\nRezultate pentru diferite valori ale lui n:\n";
    cout << "----------------------------------------\n";

    afiseaza_rezultat(a, b, n);
    cout << "\n";

    // Cerința: Afișați aproximările pentru n ∈ {10, 100, 1000} pentru a observa convergența
    int valori_n[] = {10, 100, 1000};

    for (int i = 0; i < 3; ++i) {
        int n_curent = valori_n[i];
        afiseaza_rezultat(a, b, valori_n[i]);
    }

    return 0;
}
