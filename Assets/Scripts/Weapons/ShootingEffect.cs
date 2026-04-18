using System.Collections;
using UnityEngine;

namespace Weapons
{
    public class ShootingEffect : MonoBehaviour
    {
        [SerializeField] private LineRenderer lineRenderer;
        [SerializeField] private float speed = 50f;
        [SerializeField] private float trailLength = 2f;
        private Coroutine currentAnimation = null;

        public void Shoot(Vector2 start, Vector2 end)
        {
            // Stop any previous animation immediately
            if (currentAnimation != null)
                StopCoroutine(currentAnimation);

            currentAnimation = StartCoroutine(AnimateLine(start, end));
        }

        private IEnumerator AnimateLine(Vector2 start, Vector2 end)
        {
            lineRenderer.enabled = true;
            float distance = Vector2.Distance(start, end);
            if (distance < 0.01f) 
            {
                lineRenderer.enabled = false;
                yield break;
            }
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * speed / distance;

                float startLerp = Mathf.Max(0f, t - trailLength / distance);
                float endLerp   = Mathf.Min(1f, t);

                lineRenderer.SetPosition(0, Vector2.Lerp(start, end, startLerp));
                lineRenderer.SetPosition(1, Vector2.Lerp(start, end, endLerp));

                yield return null;
            }
            lineRenderer.enabled = false;
            currentAnimation = null;
        }
    }
}