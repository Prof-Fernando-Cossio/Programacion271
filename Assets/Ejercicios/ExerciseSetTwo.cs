using System;
using System.Collections.Generic;
using UnityEngine;

public class ExerciseSetTwo : MonoBehaviour
{
    #region Methods

    // 1. Cuenta los números positivos del arreglo; el cero no es positivo.
    // Resultado esperado: 3
    private int CountPositiveNumbers(int[] numbers = null)
    {
        if (numbers == null) { numbers = new int[] { 4, -1, 0, 8, 2 }; }

        int contador = 0;
        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] > 0)
            {
                contador++;
            }
        }
        return contador;
    }

    // 2. Calcula el factorial de un entero no negativo. El factorial de 0 es 1.
    // Trabaja con valores entre 0 y 12 para que el resultado quepa en un int.
    // Resultado esperado: 120
    private int CalculateFactorial(int number = 5)
    {
        int resultado = 1;
        for (int i = 1; i <= number; i++)
        {
            resultado = resultado * i;
        }
        return resultado;
    }

    // 3. Cuenta las vocales inglesas (a, e, i, o, u) de un texto, sin distinguir mayúsculas.
    // El texto siempre es distinto de null; no cuentes vocales acentuadas.
    // Resultado esperado: 5
    private int CountVowels(string text = "Murcielago")
    {
        int contador = 0;
        string minusculas = text.ToLower();
        foreach (char letra in minusculas)
        {
            if (letra == 'a' || letra == 'e' || letra == 'i' || letra == 'o' || letra == 'u')
            {
                contador++;
            }
        }
        return contador;
    }

    // 4. Comprueba si un texto es palíndromo, leyendo igual de izquierda a derecha y viceversa.
    // El texto no contiene espacios, siempre es distinto de null y distingue mayúsculas.
    // Una cadena vacía también es palíndromo.
    // Resultado esperado: true
    private bool IsPalindrome(string text = "radar")
    {
        string invertido = "";
        for (int i = text.Length - 1; i >= 0; i--)
        {
            invertido = invertido + text[i];
        }
        return text == invertido;
    }

    // 5. Devuelve una lista nueva con los números pares de la lista recibida, en su orden original.
    // No modifiques la lista recibida. Cero es par y se conservan los valores repetidos.
    // Resultado esperado: [2, 4, 2]
    private List<int> GetEvenNumbers(List<int> numbers = null)
    {
        if (numbers == null) { numbers = new List<int> { 1, 2, 3, 4, 2 }; }

        List<int> pares = new List<int>();
        for (int i = 0; i < numbers.Count; i++)
        {
            if (numbers[i] % 2 == 0)
            {
                pares.Add(numbers[i]);
            }
        }
        return pares;
    }

    // 6. Atiende a la primera persona de la cola: quítala y devuelve su nombre.
    // Si la cola está vacía, devuelve null sin modificarla.
    // Resultado esperado: "Ana"; la cola queda ["Luis", "Sofía"].
    private string ServeNextPerson(Queue<string> people = null)
    {
        if (people == null) { people = new Queue<string>(new[] { "Ana", "Luis", "Sofía" }); }

        if (people.Count == 0)
        {
            return "";
        }
        string siguiente = people.Peek();
        people.Dequeue();
        return siguiente;
    }

    // 7. Agrega la persona indicada al final de la cola y devuelve esa misma cola.
    // El nombre siempre es distinto de null. Modifica la cola recibida.
    // Resultado esperado: ["Ana", "Luis", "Sofía"].
    private Queue<string> AddPersonToQueue(Queue<string> people = null, string person = "Sofía")
    {
        if (people == null) { people = new Queue<string>(new[] { "Ana", "Luis" }); }

        people.Enqueue(person);
        return people;
    }

    // 8. Cuenta cuántas veces aparece el número objetivo en el arreglo.
    // Resultado esperado: 3
    private int CountOccurrences(int[] numbers = null, int target = 2)
    {
        if (numbers == null) { numbers = new int[] { 2, 4, 2, 1, 2 }; }

        int contador = 0;
        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] == target)
            {
                contador++;
            }
        }
        return contador;
    }

    // 9. Suma los números enteros desde 1 hasta el número indicado, incluyéndolo.
    // El número es no negativo; para 0 devuelve 0. Usa valores entre 0 y 65535.
    // Resultado esperado: 15
    private int SumUpTo(int number = 5)
    {
        int suma = 0;
        for (int i = 1; i <= number; i++)
        {
            suma = suma + i;
        }
        return suma;
    }

    // 10. Devuelve una nueva cadena con los caracteres del texto en orden inverso.
    // El texto siempre es distinto de null.
    // Resultado esperado: "aloH"
    private string ReverseText(string text = "Hola")
    {
        string resultado = "";
        for (int i = text.Length - 1; i >= 0; i--)
        {
            resultado = resultado + text[i];
        }
        return resultado;
    }

}
