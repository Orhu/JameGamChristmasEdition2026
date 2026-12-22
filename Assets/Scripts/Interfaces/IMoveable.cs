using System;
using UnityEngine;

public interface IMoveable
{
    void MoveTo(string room, Action onDone);
    void CancelAll();
}
