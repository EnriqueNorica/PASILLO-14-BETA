using UnityEngine;

namespace Pasillo14
{
    /// <summary>Lightweight procedural 2.5D idle, walk, sprint, stun and pickup reactions.</summary>
    public sealed class Pasillo14CharacterAnimator : MonoBehaviour
    {
        private Transform[] parts = System.Array.Empty<Transform>();
        private Vector3[] basePositions = System.Array.Empty<Vector3>();
        private Pasillo14Player? player;
        private Pasillo14Enemy? teacher;
        private float actionTimer;
        private float actionStrength;

        public void Initialize(Transform? visualRoot, Pasillo14Player? playerActor = null, Pasillo14Enemy? teacherActor = null)
        {
            player = playerActor; teacher = teacherActor;
            Transform root = visualRoot != null ? visualRoot : transform;
            parts = new Transform[root.childCount]; basePositions = new Vector3[root.childCount];
            for (int i = 0; i < root.childCount; i++) { parts[i] = root.GetChild(i); basePositions[i] = parts[i].localPosition; }
        }
        public void PlayPickup() { actionTimer = .42f; actionStrength = .16f; }
        public void PlayCaught() { actionTimer = 1.1f; actionStrength = .42f; }

        private void Update()
        {
            bool moving = player != null && player.IsMoving;
            bool running = player != null && player.IsSprinting;
            bool stunned = teacher != null && teacher.IsStunned;
            float frequency = stunned ? 5f : running ? 13f : moving ? 8f : 2.4f;
            float amplitude = stunned ? .06f : running ? .13f : moving ? .075f : .025f;
            float action = actionTimer > 0f ? Mathf.Sin((1f - actionTimer) * 15f) * actionStrength : 0f;
            if (actionTimer > 0f) actionTimer -= Time.deltaTime;
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i] == null) continue;
                float phase = Time.time * frequency;
                parts[i].localPosition = basePositions[i] + new Vector3(0f, 0f, Mathf.Abs(Mathf.Sin(phase)) * amplitude + action);
                if (parts[i].name.Contains("Pierna") || parts[i].name.Contains("Brazo"))
                    parts[i].localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(phase) * (running ? 22f : 10f));
            }
        }
    }
}
