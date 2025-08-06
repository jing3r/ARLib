using System.Collections;
using UnityEngine;

namespace ARLibrary
{
    public sealed class ARObjectFactory : MonoBehaviour, ICustomizableFunc
    {
        [SerializeField]
        private Transform parent;

        public GameObject ARObjectPrefab;

        private const float delayAtStart = 0.5f;

        public void Start() 
        {
            StartCoroutine(SetARObject());
        }

        private IEnumerator SetARObject()
        {
            yield return new WaitForSeconds(delayAtStart);

            string path = (SaveStringPath.PathEducationObject + IndexStorage.instance.idObject).ToString();

            GameObject ARPrefab = Resources.Load<GameObject>(path);

            ARObjectPrefab = Instantiate(ARPrefab, parent.position, Quaternion.identity);

            ARObjectPrefab.transform.parent = parent;
        }

        public void RenderObject()
        {
            ICustomizableFunc.SetOnStoriesSwitch();
            ARObjectPrefab.SetActive(true);
        }

    }
}