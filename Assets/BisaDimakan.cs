using UnityEngine;

public class BisaDimakan : MonoBehaviour
{
    [Header("Benda Setelah Dimakan")]
    public GameObject bekasMakanan; // Tempat untuk menaruh wujud piring/gelas kosong

    private void OnTriggerEnter(Collider objekYangDitabrak)
    {
        // Mengecek apakah benda yang disentuh adalah mulut (kamera)
        if (objekYangDitabrak.gameObject.CompareTag("Mulut"))
        {
            Debug.Log("Nyam nyam! " + gameObject.name + " berhasil dimakan!");
            
            // Memunculkan bekas makanan (jika kolomnya sudah kita isi di Inspector)
            if (bekasMakanan != null)
            {
                GameObject bekas = Instantiate(bekasMakanan, transform.position, transform.rotation);
                
                // Opsional: Pastikan bekas makanannya bisa jatuh (punya gravitasi)
                Rigidbody rb = bekas.GetComponent<Rigidbody>();
                if(rb != null) rb.isKinematic = false;
            }

            // Menghilangkan makanan yang utuh
            Destroy(gameObject);
        }
    }
}