using UnityEngine;

public class ObjectState : MonoBehaviour
{
    public enum State
    {
        start,
        drop,
        stop,
        move,
        none,
    }

    private State state;

    public State objectState
    {
        get
        {
            return state;
        }
        set
        {
            state = value;
        }
    }
}
