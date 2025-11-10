using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestController : MonoBehaviour
{
    [SerializeField] private PropDatabase propDatabase;
    
    private PropData selectedPropData;
    
    [SerializeField] private BbolBbolController bbolController;
    
    
    async void Start()
    {
        propDatabase = await ResourceManager.Instance.LoadAssetAsync<PropDatabase>("PropDatabase", "SO/");
        selectedPropData = propDatabase.GetRandomPropData();
        
        await ObjectPoolManager.Instance.RegisterPoolAsync(selectedPropData.propName, selectedPropData.path);
    }

    async void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            List<PickableProp> propsToCarry = new List<PickableProp>();
            
            var obj = await ObjectPoolManager.Instance.GetObjectAsync(selectedPropData.propName, selectedPropData.path, null, bbolController.transform.position);
            var pickableProp = obj.GetComponent<PickableProp>();
            if (pickableProp != null)
            {
                propsToCarry.Add(pickableProp);
            }
            
            bbolController.StartCarryProps(propsToCarry);
        }
    }
}
