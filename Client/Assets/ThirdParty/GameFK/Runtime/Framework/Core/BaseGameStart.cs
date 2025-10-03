

using UnityEngine;

public class BaseGameStart : MonoBehaviour
{
    public void GameFKInitDone()
    {
        OnGameFKInitDone();
    }

    protected virtual void OnGameFKInitDone()
    {

    }
}