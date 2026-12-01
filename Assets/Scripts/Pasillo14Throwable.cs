using UnityEngine;

namespace Pasillo14
{
    /// <summary>Collectible ball and short-lived projectile used to stun the teacher.</summary>
    [RequireComponent(typeof(CircleCollider2D))]
    public sealed class Pasillo14Throwable : MonoBehaviour
    {
        public enum Kind { PaperBall, LimeBottle, BlueBottle }
        private const float ProjectileSpeed = 10f;
        private const float ProjectileLifetime = 2.2f;

        private Pasillo14Game? game;
        private Rigidbody2D? body;
        private bool isProjectile;
        private bool spent;
        private float lifetime;
        private Vector3 startPosition;
        private float phase;
        private Kind kind;

        public void InitializePickup(Pasillo14Game owner, Kind itemKind)
        {
            game = owner;
            kind = itemKind;
            startPosition = transform.position;
            phase = Random.Range(0f, Mathf.PI * 2f);
        }

        public void InitializeProjectile(Pasillo14Game owner, Vector2 direction, Collider2D? playerCollider, Kind itemKind)
        {
            game = owner;
            kind = itemKind;
            isProjectile = true;
            lifetime = ProjectileLifetime;
            var collider = GetComponent<Collider2D>();
            collider.isTrigger = true;
            body = GetComponent<Rigidbody2D>();
            if (body == null)
                body = gameObject.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.linearVelocity = direction.normalized * ProjectileSpeed;
            if (playerCollider != null)
                Physics2D.IgnoreCollision(collider, playerCollider, true);
        }

        private void Update()
        {
            if (isProjectile)
            {
                lifetime -= Time.deltaTime;
                transform.Rotate(360f * Time.deltaTime, 0f, 540f * Time.deltaTime, Space.Self);
                if (lifetime <= 0f)
                {
                    spent = true;
                    Destroy(gameObject);
                }
                return;
            }

            transform.position = startPosition + Vector3.forward * (Mathf.Sin(Time.time * 3f + phase) * 0.08f);
            transform.Rotate(0f, 0f, 70f * Time.deltaTime, Space.Self);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (spent)
                return;
            if (!isProjectile)
            {
                if (other.GetComponent<Pasillo14Player>() != null)
                {
                    spent = true;
                    game?.AddThrowable(kind);
                    Destroy(gameObject);
                }
                return;
            }

            var enemy = other.GetComponent<Pasillo14Enemy>();
            if (enemy != null)
            {
                spent = true;
                game?.StunTeacher();
                CreateImpactBurst();
                Destroy(gameObject);
                return;
            }

            if (!other.isTrigger)
            {
                spent = true;
                CreateImpactBurst();
                Destroy(gameObject);
            }
        }

        private void CreateImpactBurst()
        {
            var effect = new GameObject("Destello de impacto");
            effect.transform.position = transform.position;
            var particles = effect.AddComponent<ParticleSystem>();
            var main = particles.main;
            main.duration = 0.45f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.22f, 0.48f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.4f, 3.2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.07f, 0.16f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.20f, 0.92f, 1f), new Color(1f, 0.86f, 0.28f));
            main.gravityModifier = 0f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = particles.emission;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 16) });
            var shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.08f;
            var renderer = effect.GetComponent<ParticleSystemRenderer>();
            if (renderer != null)
                renderer.renderMode = ParticleSystemRenderMode.Billboard;
            particles.Play();
            Destroy(effect, 1.2f);
        }
    }
}
