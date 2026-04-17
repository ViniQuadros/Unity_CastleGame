using UnityEngine;

public class GetBootsStatus : MonoBehaviour
{
    [SerializeField] private BootsStats bootsStats;

    public BootsStats GetBootsStats()
    {
        return bootsStats;
    }
}
