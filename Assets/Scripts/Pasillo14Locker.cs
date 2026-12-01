using UnityEngine;
using UnityEngine.InputSystem;

namespace Pasillo14
{
    /// <summary>One-use-per-cooldown hide spot; hides the player for at most ten seconds.</summary>
    public sealed class Pasillo14Locker : MonoBehaviour
    {
        private Pasillo14Game? game;
        private Transform? door;
        private float readyAt;
        private float doorAngle;
        private bool occupied;

        public void Initialize(Pasillo14Game owner, Transform? lockerDoor)
        { game = owner; door = lockerDoor; }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (other.GetComponent<Pasillo14Player>() == null || Keyboard.current == null) return;
            if (Keyboard.current.eKey.wasPressedThisFrame && Time.time >= readyAt && !occupied)
            {
                if (game != null && game.TryHidePlayer())
                {
                    occupied = true;
                    readyAt = Time.time + 20f;
                    game.RecordEvent("Se escondió en un casillero azul");
                }
            }
        }

        private void Update()
        {
            if (door == null) return;
            float target = occupied ? -105f : 0f;
            doorAngle = Mathf.MoveTowards(doorAngle, target, 260f * Time.deltaTime);
            door.localRotation = Quaternion.Euler(0f, 0f, doorAngle);
            if (occupied && game != null && !game.IsPlayerHidden) occupied = false;
        }
    }
}
