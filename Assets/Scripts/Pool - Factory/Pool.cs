using System;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;

public class Pool <T> where T : UnityEngine.Object
{
    // Un "delegado" que guarda la creación del objeto
    Func<T> _factoryMethod;

    // Delegados para saber cómo se prende y cómo se apaga el objeto
    Action<T> _turnOn;
    Action<T> _turnOff;

    Action<T> _setParent;

    //Bolsa de objetos disponibles para su uso
    Stack<T> _currentStock;

    public Pool(Func<T> factoryMethod, Action<T> turnOn, Action<T> turnOff, Action<T> setParent, int startAmount)
    {
        _factoryMethod = factoryMethod;
        _turnOn = turnOn;
        _turnOff = turnOff;
        _setParent = setParent;

        _currentStock = new Stack<T>();

        for (int i = 0; i < startAmount; i++)
        {
            var newObject = _factoryMethod();
            _setParent(newObject);
            _turnOff(newObject);
            _currentStock.Push(newObject);
        }
    }

    public T GetObject()
    {
        T obj;

        if (_currentStock.Count > 0)
        {
            obj = _currentStock.Pop();
        }
        else
        {
            obj = _factoryMethod();
            _setParent(obj);
        }

        _turnOn(obj);

        return obj;
    }

    public void ReturnToPool(T obj) 
    {
        _turnOff(obj);

        _currentStock.Push(obj);
    }
}
