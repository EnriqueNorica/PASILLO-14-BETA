using UnityEngine;

namespace Pasillo14
{
    /// <summary>Spots the player inside a forward cone and pursues the last seen position.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class Pasillo14Enemy : MonoBehaviour
    {
        private const float ViewDistance = 4.8f;
        private const float ViewHalfAngle = 42f;
        private const float MoveSpeed = 3.05f;
        private const float PatrolSpeed = 1.55f;
        private const float CatchDistance = 0.75f;
        private const float SearchDuration = 6f;

        private Pasillo14Game? game;
        private Pasillo14Player? player;
        private Rigidbody2D? body;
        private Collider2D? ownCollider;
        private Vector2 facing = Vector2.left;
        private Vector2 lastSeenPosition;
        private Vector2 patrolTarget;
        private float searchTimer;
        private float patrolWaitTimer;
        private bool chasing;
        private float stunTimer;
        private GameObject? stunIndicator;
        private readonly System.Collections.Generic.List<Material> stunMaterials = new System.Collections.Generic.List<Material>();

        public bool IsChasing => chasing;
        public bool IsStunned => stunTimer > 0f;

        public void Initialize(Pasillo14Game owner, Pasillo14Player? target, Rigidbody2D rigidbody)
        {
            game = owner;
            player = target;
            body = rigidbody;
            ownCollider = GetComponent<Collider2D>();
            patrolTarget = body.position;
            CreateStunIndicator();
            PickPatrolTarget();

            if (player != null)
            {
                Vector2 toPlayer = (Vector2)(player.transform.position - transform.position);
                if (toPlayer.sqrMagnitude > 0.001f)
                    Face(toPlayer.normalized);
            }
        }

        private void Update()
        {
            if (game != null && !game.GameplayActive)
            {
                if (body != null) body.linearVelocity = Vector2.zero;
                return;
            }
            if (stunTimer > 0f)
            {
                stunTimer = Mathf.Max(0f, stunTimer - Time.deltaTime);
                if (body != null)
                    body.linearVelocity = Vector2.zero;
                if (stunIndicator != null)
                {
                    stunIndicator.SetActive(stunTimer > 0f);
                    stunIndicator.transform.Rotate(0f, 0f, 90f * Time.deltaTime, Space.Self);
                }
                return;
            }

            if (stunIndicator != null && stunIndicator.activeSelf)
                stunIndicator.SetActive(false);
            if (player == null || game == null)
                return;
            if (player.IsHidden)
            {
                chasing = false;
                searchTimer = 0f;
                return;
            }

            if (game.TryConsumeTeacherAlert(out Vector2 alertPosition) && Vector2.Distance(transform.position, alertPosition) <= 7.5f)
            {
                chasing = true;
                lastSeenPosition = alertPosition;
                searchTimer = SearchDuration;
            }

            Vector2 toPlayer = (Vector2)(player.transform.position - transform.position);
            if (toPlayer.magnitude <= CatchDistance)
            {
                game.CaughtByEnemy();
                return;
            }

            if (CanSeePlayer(toPlayer))
            {
                chasing = true;
                searchTimer = SearchDuration;
                lastSeenPosition = player.transform.position;
            }
            else if (chasing)
            {
                searchTimer -= Time.deltaTime;
                if (searchTimer <= 0f)
                {
                    chasing = false;
                    patrolTarget = body != null ? body.position : (Vector2)transform.position;
                    patrolWaitTimer = Random.Range(0.5f, 1.4f);
                }
            }
            else if (patrolWaitTimer > 0f)
            {
                patrolWaitTimer -= Time.deltaTime;
            }
            else if (body != null && Vector2.Distance(body.position, patrolTarget) < 0.45f)
            {
                PickPatrolTarget();
            }
        }

        private bool CanSeePlayer(Vector2 toPlayer)
        {
            float distance = toPlayer.magnitude;
            if (distance > ViewDistance || distance <= 0.001f)
                return false;

            Vector2 direction = toPlayer / distance;
            if (Vector2.Dot(facing, direction) < Mathf.Cos(ViewHalfAngle * Mathf.Deg2Rad))
                return false;

            Vector2 origin = transform.position;
            Vector2 target = player!.transform.position;
            RaycastHit2D[] hits = Physics2D.LinecastAll(origin, target);
            foreach (RaycastHit2D hit in hits)
            {
                Collider2D obstacle = hit.collider;
                if (obstacle == null || obstacle.isTrigger || obstacle == ownCollider)
                    continue;
                if (obstacle.transform == player.transform || obstacle.transform.IsChildOf(player.transform))
                    continue;

                // Any solid collider (walls, tables, or other solid props) blocks the view ray.
                return false;
            }

            return true;
        }

        private void FixedUpdate()
        {
            if (game != null && !game.GameplayActive)
            {
                if (body != null) body.linearVelocity = Vector2.zero;
                return;
            }
            if (body != null && stunTimer > 0f)
            {
                body.linearVelocity = Vector2.zero;
                return;
            }
            if (body == null || player == null)
                return;

            Vector2 current = body.position;
            Vector2 destination;
            float speed;
            if (chasing && game != null)
            {
                destination = game.GetPursuitWaypoint(current, lastSeenPosition);
                speed = game.TeacherSpeed;
            }
            else
            {
                destination = patrolTarget;
                speed = PatrolSpeed;
                if (patrolWaitTimer > 0f)
                    destination = current;
            }
            Vector2 offset = destination - current;
            if (offset.sqrMagnitude < 0.02f)
            {
                body.linearVelocity = Vector2.zero;
                return;
            }

            Vector2 direction = offset.normalized;
            Face(direction);
            body.MovePosition(current + direction * (speed * Time.fixedDeltaTime));
        }

        public void Stun(float duration = 5f)
        {
            // Repeated hits cannot stack or extend a stun beyond the five-second cap.
            if (stunTimer <= 0f) stunTimer = Mathf.Clamp(duration, 0f, 5f);
            chasing = false;
            patrolWaitTimer = stunTimer;
            if (body != null)
                body.linearVelocity = Vector2.zero;
            if (stunIndicator != null)
                stunIndicator.SetActive(true);
        }

        private void CreateStunIndicator()
        {
            stunIndicator = new GameObject("Destellos de aturdimiento");
            stunIndicator.transform.SetParent(transform, false);
            stunIndicator.transform.localPosition = new Vector3(0f, 0.04f, 1.86f);
            for (int i = 0; i < 3; i++)
            {
                var orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                orb.name = "Destello";
                orb.transform.SetParent(stunIndicator.transform, false);
                float angle = i * Mathf.PI * 2f / 3f;
                orb.transform.localPosition = new Vector3(Mathf.Cos(angle) * 0.34f, Mathf.Sin(angle) * 0.22f, 0f);
                orb.transform.localScale = Vector3.one * 0.15f;
                var collider = orb.GetComponent<Collider>();
                if (collider != null)
                    collider.enabled = false;
                var renderer = orb.GetComponent<Renderer>();
                if (renderer != null)
                {
                    var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                    if (shader != null)
                    {
                        var material = new Material(shader) { color = new Color(1f, 0.82f, 0.16f) };
                        if (material.HasProperty("_BaseColor"))
                            material.SetColor("_BaseColor", new Color(1f, 0.82f, 0.16f));
                        renderer.sharedMaterial = material;
                        stunMaterials.Add(material);
                    }
                }
            }
            stunIndicator.SetActive(false);
        }

        private void OnDestroy()
        {
            foreach (Material material in stunMaterials)
                if (material != null)
                    Destroy(material);
        }

        private void PickPatrolTarget()
        {
            if (game == null)
                return;

            patrolTarget = game.GetRandomHallwayPatrolPoint();
            patrolWaitTimer = Random.Range(0.8f, 2f);
        }

        private void Face(Vector2 direction)
        {
            if (direction.sqrMagnitude < 0.001f)
                return;

            facing = direction.normalized;
            transform.rotation = Quaternion.Euler(0f, 0f,
                Mathf.Atan2(facing.y, facing.x) * Mathf.Rad2Deg - 90f);
        }
    }
}
