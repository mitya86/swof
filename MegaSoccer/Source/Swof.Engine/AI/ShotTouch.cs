namespace Swof.Engine.AI;

/// <summary>What a computer player does with the stick just after his shot has left, as a person can.</summary>
public enum ShotTouch
{
    /// <summary>Nothing: the shot goes where it was struck.</summary>
    None,

    /// <summary>Curls a shot at the near post out of the goalkeeper's reach. A gentle curl also lifts the ball a little.</summary>
    Curl,

    /// <summary>Curls like <see cref="Curl"/>, and lifts a shot from distance over the goalkeeper's reach.</summary>
    CurlAndLift
}
