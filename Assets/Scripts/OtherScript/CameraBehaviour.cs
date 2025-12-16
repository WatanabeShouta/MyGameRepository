using UnityEngine;

/// <summary>
/// カメラ制御クラス
/// </summary>
public class CameraBehaviour : MonoBehaviour
{
    public GameObject player; //プレイヤーオブジェクト
    public float followSpeed; //追従速度

    //カメラの相対位置
    private readonly Vector3 CAMERA_OFFSET = new Vector3(0, 5.0f, -7.5f);
    //カメラの固定回転
    private readonly Quaternion CAMERA_FIXED_ROTATION = Quaternion.Euler(15.0f, 0, 0);

    private void LateUpdate()
    {
        if (player == null) return;

        //プレイヤーの位置を取得する
        Vector3 playerPos = player.transform.position;
        //カメラの位置を補正する
        float angleRad = CAMERA_FIXED_ROTATION.eulerAngles.x * Mathf.Deg2Rad;
        float adjustment = Mathf.Tan(angleRad) * Mathf.Abs(CAMERA_OFFSET.z);
        //プレイヤーの位置の高さを取得する
        float playerHeight = playerPos.y + adjustment;
        //プレイヤーの位置の高さまで追従する
        float cameraHeight
            = Mathf.Lerp(this.transform.position.y, playerHeight, Time.deltaTime * followSpeed);
        //プレイヤーとの相対位置を取得する
        Vector3 cameraPos = new Vector3(
            playerPos.x + CAMERA_OFFSET.x,
            cameraHeight,
            playerPos.z + CAMERA_OFFSET.z
            );
        //カメラの位置の高さを更新する
        cameraPos.y = cameraHeight;
        //プレイヤーの位置を更新する
        this.transform.position = cameraPos;
        //カメラの回転を固定する
        this.transform.rotation = CAMERA_FIXED_ROTATION;
    }
}
