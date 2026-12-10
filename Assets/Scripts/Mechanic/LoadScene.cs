using UnityEngine;
using UnityEngine.SceneManagement;

//abstract เป็นคลาสโครงสร้าง จะใส่ใน GameObject ไม่ได้, ต้องใช้คลาสลูก
public abstract class LoadScene : MonoBehaviour
{
    /// <summary>
    /// โหลดซีนแบบมีการป้องกันการต่อสู้โดยไม่ได้สวมใส่การ์ด
    /// </summary>
    /// <param name="sceneName"></param>
    public virtual void Load(string sceneName)
    {
        if (!HasTeam()) return;
        SceneManager.LoadScene(sceneName);
    }

    /// <summary>
    /// ตรวจว่ามีการ์ดทีมที่สวมใส่หรือไม่
    /// </summary>
    /// <returns></returns>
    protected bool HasTeam()
    {
        return EquipmentManager.Instance.TeamCount > 0;
    }
}
