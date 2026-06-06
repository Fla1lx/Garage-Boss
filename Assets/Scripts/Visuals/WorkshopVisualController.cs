using GarageBoss.Core;
using GarageBoss.Workshop;
using UnityEngine;

namespace GarageBoss.Visuals
{
    public sealed class WorkshopVisualController : MonoBehaviour
    {
        [SerializeField] private GameObject carPlaceholderPrefab;
        [SerializeField] private GameObject serviceBayPlaceholderPrefab;
        [SerializeField] private GameObject environmentPlaceholderPrefab;
        [SerializeField] private Transform visualRoot;
        [SerializeField] private bool configureIsometricCamera = true;

        private GameManager gameManager;
        private float nextRefreshTime;

        private void Start()
        {
            gameManager = GameManager.Instance;
            if (gameManager == null)
            {
                enabled = false;
                return;
            }

            EnsureRoot();
            ConfigureCamera();
            Subscribe();
            RebuildVisuals();
        }

        private void OnDestroy()
        {
            if (gameManager == null)
            {
                return;
            }

            if (gameManager.Queue != null)
            {
                gameManager.Queue.QueueChanged -= HandleGameStateChanged;
            }

            if (gameManager.Workshop != null)
            {
                gameManager.Workshop.WorkshopChanged -= HandleGameStateChanged;
            }
        }

        private void Subscribe()
        {
            gameManager.Queue.QueueChanged += HandleGameStateChanged;
            gameManager.Workshop.WorkshopChanged += HandleGameStateChanged;
        }

        private void HandleGameStateChanged()
        {
            if (Time.time < nextRefreshTime)
            {
                return;
            }

            nextRefreshTime = Time.time + 0.25f;
            RebuildVisuals();
        }

        private void RebuildVisuals()
        {
            EnsureRoot();
            ClearRoot();
            CreateEnvironment();
            CreateServiceBays();
            CreateQueueCars();
        }

        private void EnsureRoot()
        {
            if (visualRoot != null)
            {
                return;
            }

            GameObject root = new GameObject("Workshop Visual Root");
            root.transform.SetParent(transform, false);
            visualRoot = root.transform;
        }

        private void ClearRoot()
        {
            for (int i = visualRoot.childCount - 1; i >= 0; i--)
            {
                Destroy(visualRoot.GetChild(i).gameObject);
            }
        }

        private void CreateEnvironment()
        {
            if (environmentPlaceholderPrefab != null)
            {
                Instantiate(environmentPlaceholderPrefab, Vector3.zero, Quaternion.identity, visualRoot);
                return;
            }

            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Low Poly Placeholder Floor";
            floor.transform.SetParent(visualRoot, false);
            floor.transform.position = new Vector3(0f, -0.08f, 0f);
            floor.transform.localScale = new Vector3(8.5f, 0.15f, 9f);
            SetColor(floor, new Color(0.24f, 0.28f, 0.27f, 1f));

            GameObject office = GameObject.CreatePrimitive(PrimitiveType.Cube);
            office.name = "Placeholder Office";
            office.transform.SetParent(visualRoot, false);
            office.transform.position = new Vector3(-3.4f, 0.45f, 2.7f);
            office.transform.localScale = new Vector3(1.4f, 0.9f, 1.2f);
            SetColor(office, new Color(0.78f, 0.62f, 0.32f, 1f));
        }

        private void CreateServiceBays()
        {
            int count = Mathf.Max(1, gameManager.Workshop.ServiceBayCount);

            for (int i = 0; i < count; i++)
            {
                Vector3 bayPosition = GetBayPosition(i);
                GameObject bay = CreateBayVisual(i, bayPosition);

                if (i < gameManager.Workshop.ServiceBays.Count && gameManager.Workshop.ServiceBays[i].CurrentOrder != null)
                {
                    GameObject car = CreateCarVisual($"Servicing Car {i + 1}", bayPosition + new Vector3(0f, 0.22f, 0f));
                    car.transform.SetParent(bay.transform, true);
                }
            }
        }

        private GameObject CreateBayVisual(int index, Vector3 position)
        {
            if (serviceBayPlaceholderPrefab != null)
            {
                return Instantiate(serviceBayPlaceholderPrefab, position, Quaternion.identity, visualRoot);
            }

            GameObject bay = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bay.name = $"Low Poly Placeholder Bay {index + 1}";
            bay.transform.SetParent(visualRoot, false);
            bay.transform.position = position;
            bay.transform.localScale = new Vector3(2.2f, 0.16f, 2.9f);
            SetColor(bay, new Color(0.18f, 0.22f, 0.24f, 1f));

            GameObject lift = GameObject.CreatePrimitive(PrimitiveType.Cube);
            lift.name = "Lift Marker";
            lift.transform.SetParent(bay.transform, false);
            lift.transform.localPosition = new Vector3(0f, 0.18f, 0f);
            lift.transform.localScale = new Vector3(0.18f, 0.2f, 1.9f);
            SetColor(lift, new Color(0.88f, 0.58f, 0.18f, 1f));

            return bay;
        }

        private void CreateQueueCars()
        {
            int queueCount = gameManager.Queue.Count;
            for (int i = 0; i < queueCount; i++)
            {
                Vector3 position = new Vector3(-2.7f + i * 1.1f, 0.15f, -3.1f);
                CreateCarVisual($"Queued Car {i + 1}", position);
            }
        }

        private GameObject CreateCarVisual(string name, Vector3 position)
        {
            if (carPlaceholderPrefab != null)
            {
                return Instantiate(carPlaceholderPrefab, position, Quaternion.identity, visualRoot);
            }

            GameObject carRoot = new GameObject(name);
            carRoot.transform.SetParent(visualRoot, false);
            carRoot.transform.position = position;

            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "Body";
            body.transform.SetParent(carRoot.transform, false);
            body.transform.localPosition = Vector3.zero;
            body.transform.localScale = new Vector3(0.9f, 0.28f, 1.45f);
            SetColor(body, new Color(0.22f, 0.54f, 0.82f, 1f));

            GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
            roof.name = "Roof";
            roof.transform.SetParent(carRoot.transform, false);
            roof.transform.localPosition = new Vector3(0f, 0.28f, -0.08f);
            roof.transform.localScale = new Vector3(0.58f, 0.24f, 0.78f);
            SetColor(roof, new Color(0.12f, 0.22f, 0.3f, 1f));

            return carRoot;
        }

        private Vector3 GetBayPosition(int index)
        {
            float x = index == 0 ? -1.25f : 1.25f;
            return new Vector3(x, 0.05f, 0.8f);
        }

        private void ConfigureCamera()
        {
            if (!configureIsometricCamera)
            {
                return;
            }

            Camera camera = Camera.main;
            if (camera == null)
            {
                GameObject cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                camera = cameraObject.AddComponent<Camera>();
            }

            camera.orthographic = true;
            camera.orthographicSize = 5.8f;
            camera.transform.position = new Vector3(5.5f, 6.6f, -7f);
            camera.transform.rotation = Quaternion.Euler(55f, -38f, 0f);
            camera.backgroundColor = new Color(0.13f, 0.16f, 0.18f, 1f);
        }

        private static void SetColor(GameObject target, Color color)
        {
            Renderer renderer = target.GetComponent<Renderer>();
            if (renderer == null)
            {
                return;
            }

            renderer.material.color = color;
        }
    }
}
