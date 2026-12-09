from functools import reduce
from math import isqrt

def putere(x, n):
    if n == 0:
        return 1
    return x * putere(x, n - 1)

def este_patrat_perfect(x):
    radacina = isqrt(x)
    return radacina * radacina == x

def proceseaza_lista(nume_lista):
    patrate_perfecte = filter(este_patrat_perfect, nume_lista)
    
    inversuri = map(lambda x: 1 / x, patrate_perfecte)
    
    suma_totala = reduce(lambda acc, val: acc + val, inversuri, 0)
    
    return suma_totala

if __name__ == "__main__":
    N = 10
    lista_initiala = list(range(1, N + 1))
    
    rezultat = proceseaza_lista(lista_initiala)
    
    print(f"Lista: {lista_initiala}")
    print(f"Rezultat S(N): {rezultat}")
    
    print(f"Putere(2, 3) = {putere(2, 3)}")