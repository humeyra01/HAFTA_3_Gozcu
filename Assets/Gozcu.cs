using UnityEngine;

public class Gozcu : MonoBehaviour
{
    public Transform hedef;           // Player objesini buraya sürükleyeceğiz
    public float menzil = 15.0f;      // Görüş menzili
    public float gorusAcisi = 90.0f;  // Toplam görüş açısı (derece)
    public float donusHizi = 3.0f;    // Gördüğünde hedefe dönme hızı

    void Update()
    {
        if (hedef == null) return;

        bool goruyor = IsInFov3D(transform.position, transform.forward, hedef.position, gorusAcisi, menzil);
        int yon = SideOf3D(transform.position, transform.forward, hedef.position);

        if (goruyor)
        {
            // Gördüğünde rengini kırmızı yap ve hedefe doğru dön
            GetComponent<Renderer>().material.color = Color.red;

            Vector3 yonVektor = hedef.position - transform.position;
            yonVektor.y = 0; // Sadece yatayda dönsün
            if (yonVektor.sqrMagnitude > 0.001f)
            {
                Quaternion hedefRot = Quaternion.LookRotation(yonVektor);
                transform.rotation = Quaternion.Slerp(transform.rotation, hedefRot, donusHizi * Time.deltaTime);
            }

            string yonMetin = yon == 1 ? "SOLDA" : (yon == -1 ? "SAGDA" : "TAM ONUNDE");
            Debug.Log($"GOZCU: Hedef GORULDU! ({yonMetin})");
        }
        else
        {
            // Görmüyorsa rengini yeşil yap
            GetComponent<Renderer>().material.color = Color.green;
        }
    }

    // 1. Hafta ödevindeki kare mesafe ve cos eşiği mantığı (3B Unity)
    bool IsInFov3D(Vector3 agent, Vector3 heading, Vector3 target, float fovDeg, float range)
    {
        Vector3 toTarget = target - agent;
        toTarget.y = 0; // Yatay düzlem (XZ)

        float distSq = toTarget.sqrMagnitude;
        if (distSq > range * range) return false;
        if (distSq < 1e-6f) return true;

        Vector3 flatHeading = heading;
        flatHeading.y = 0;
        flatHeading.Normalize();

        float dot = Vector3.Dot(flatHeading, toTarget);
        float cosHalf = Mathf.Cos((fovDeg * 0.5f) * Mathf.Deg2Rad);

        if (cosHalf >= 0)
        {
            if (dot < 0) return false;
            return (dot * dot) >= (distSq * cosHalf * cosHalf) - 1e-5f;
        }
        else
        {
            if (dot >= 0) return true;
            return (dot * dot) <= (distSq * cosHalf * cosHalf) + 1e-5f;
        }
    }

    // Unity sol el sistemi sağ/sol testi
    int SideOf3D(Vector3 agent, Vector3 heading, Vector3 target)
    {
        Vector3 flatHeading = new Vector3(heading.x, 0, heading.z);
        Vector3 flatTarget = new Vector3(target.x - agent.x, 0, target.z - agent.z);
        float crossY = Vector3.Cross(flatHeading, flatTarget).y;

        if (Mathf.Abs(crossY) < 1e-5f) return 0;
        return crossY > 0 ? -1 : 1; // -1 sağ, +1 sol
    }

    // Unity sahnesinde (Scene) görüş menzilini çizgiyle görmek için
    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, menzil);

        Vector3 solSinir = Quaternion.Euler(0, -gorusAcisi * 0.5f, 0) * transform.forward * menzil;
        Vector3 sagSinir = Quaternion.Euler(0, gorusAcisi * 0.5f, 0) * transform.forward * menzil;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(transform.position, transform.position + solSinir);
        Gizmos.DrawLine(transform.position, transform.position + sagSinir);
    }
}
