# Eliminar números impares de una lista (C#)

## Descripción

Este programa solicita 10 números enteros al usuario, los guarda en una lista (`List<int>`) y luego crea una nueva lista que contiene únicamente los números pares.

## Temas utilizados

* `List<int>`
* Ciclo `for`
* Ciclo `foreach`
* Condicionales (`if`)
* Operador módulo (`%`)

## ¿Cómo funciona?

1. Se crea una lista vacía para almacenar números.
2. Se piden 10 números al usuario y se guardan en la lista.
3. Se crea una segunda lista para almacenar solo números pares.
4. Se recorre la lista original:

   * Si el número es par (`% 2 == 0`), se agrega a la nueva lista.
5. Se muestran los números pares en consola.

## Ejemplo de ejecución

```id="w7z1fa"
Ingrese el número 1: 1
Ingrese el número 2: 2
Ingrese el número 3: 3
Ingrese el número 4: 4
Ingrese el número 5: 5
Ingrese el número 6: 6
Ingrese el número 7: 7
Ingrese el número 8: 8
Ingrese el número 9: 9
Ingrese el número 10: 10

Números pares:
2
4
6
8
10
```

## Notas

* Los números impares no se eliminan de la lista original, solo se filtran.
* Se crea una nueva lista para almacenar los resultados.
* El operador `%` permite verificar si un número es par o impar.

---

## Autor 

Felipe Corredor 