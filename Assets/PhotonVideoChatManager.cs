using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Runtime.InteropServices;
using System;
using System.Linq;
using System.Threading.Tasks;

public class PhotonVideoChatManager : MonoBehaviour
{
    private const int INPUT_SIZE = 256;
    private const int FPS = 30;
    private const int SEND_PACKET_BRANK = 10;
    private const int res_x = 1980;
    private const int res_y = 1080;

    [SerializeField]
    private PhotonView m_photonView;
    //[SerializeField]
    //private RawImage test_image;
    //[SerializeField]
    //RawImage _rawimage;
    //public static WebCamTexture _webcamtexture;
    [SerializeField]
    private Sprite video_sprite;

    //private Hashtable<int, Color32>();
    public List<string> rawimagename_list { get; private set; }

    private Dictionary<int, RawImage> rawimage_dic;
    private Dictionary<int,int> rawimage_number;
    private List<int> sprite_device_number;
    private List<int> player_id_number;

    private List<int> webcam_sendadress;

    private OnlinePortPanelStates OPPS;

    private int data_send_count = 0;

    //ウェブカメラの名称を保存するクラス
    //public List<string> webcamdevice_list { get; private set; }
    public List<string> webcamdevice_list { get; private set; }
    private List<WebCamDevice> webcamdevices_list;
    public static WebCamTexture[] webcamtexture_list;
    public int webcam_length { get; private set; }

    private Dictionary<int,List<int>> count_usewebcam_texture;

    private void Awake()
    {
        webcamdevice_list = new List<string>();
        webcamdevices_list = new List<WebCamDevice>();
        StartCoroutine(WebCameraTexture_Set());
        count_usewebcam_texture = new Dictionary<int, List<int>>();
    }

    /// <summary>
    /// ウェブカメラデバイスの名前を格納する
    /// </summary>
    /// <returns></returns>
    IEnumerator WebCameraTexture_Set()
    {
        try
        {
            var device = WebCamTexture.devices;
            webcam_length = device.Length;
            if (webcam_length == 0)
            {
                yield break;
            }

            Debug.Log("device.Length" + device.Length);
            webcamtexture_list = new WebCamTexture[webcam_length];
            /*
            yield return Application.RequestUserAuthorization(UserAuthorization.WebCam);
            if (Application.HasUserAuthorization(UserAuthorization.WebCam))
            {
                Debug.Log("webcam found");
            }
            else
            {
                Debug.Log("webcam not found");
            }
            */
            for (int i = 0; i < device.Length; i++)
            {
                webcamdevices_list.Add(device[i]);
                webcamdevice_list.Add(device[i].name);
            }

            Debug.Log("WebCamDeviceCheck_OK");
        }
        catch(Exception e)
        {
            Debug.Log("WebCamDeviceError:: " + e);
        }

        yield return null;
    }

    // Start is called before the firs//t frame update
    void Start()
    {        

        OPPS = FindObjectOfType<OnlinePortPanelStates>();
        rawimage_dic = new Dictionary<int, RawImage>();
        rawimage_number = new Dictionary<int, int>();
        rawimagename_list = new List<string>();
        webcam_sendadress = new List<int>();
        sprite_device_number = new List<int>();
        player_id_number = new List<int>();

        WebCameraTexture_Start();
    }

    void FixedUpdate()
    {
        
        if (PhotonNetwork.connected)
        {
            for (int i = 0; i < webcam_length; i++)
            {
                if (webcamtexture_list[i] != null)
                {
                    if (webcamtexture_list[i].isReadable)
                    {
                        if (webcamtexture_list[i].didUpdateThisFrame)
                        {
                            data_send_count++;
                            if (data_send_count > SEND_PACKET_BRANK)
                            {
                                m_photonView.RefreshRpcMonoBehaviourCache();
                                //StartCoroutine(TextureByteSend(webcamtexture_list[i], i));
                                TextureByteSend_Async(webcamtexture_list[i], i);
                                data_send_count = 0;
                            }

                        }
                    }
                }
            }
        }

    }
    /// <summary>
    /// ウェブカメラの設定を行う
    /// </summary>
    private void WebCameraTexture_Start()
    {
        try
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            int nums = scene.buildIndex;
            //UnityEngine.Debug.Log("SceneManager.ActiveScene " + num.ToString());

            switch (nums)
            {
                case 0:
                    //titlescene
                    this.enabled = false;
                    return;
                case 1:
                    //vibemanstate
                    break;
                case 2:
                    //ratchandtimerscene
                    break;
                case 3:
                    //groupsessionscene
                    if (!PhotonNetwork.connected)
                    {
                        break;
                    }
                    else
                    {
                        this.enabled = false;
                        return;
                    }
            }
        }
        finally
        {

        }


        int num = webcamdevice_list.Count;
        for (int i = 0; i < num; i++)
        {
            if (PhotonNetwork.connected)
                webcamtexture_list[i] = new WebCamTexture(webcamdevices_list[i].name, (int)(res_x/4.5f), (int)(res_y/4.5f), FPS/6);
            else
                webcamtexture_list[i] = new WebCamTexture(webcamdevices_list[i].name, (int)(res_x / 1.5f), (int)(res_y / 1.5f), FPS);

            if (webcamtexture_list[i].isReadable)
            {
                Debug.Log("tex_webcam " + webcamtexture_list[i].width + ":" + webcamtexture_list[i].height);
                //webcamtexture_list[i].Play();
                if (PhotonNetwork.connected)
                {
                    PhotonNetwork.UseRpcMonoBehaviourCache = true;
                    StartCoroutine(VideoChat_RawImage_Send(i));
                }
                else
                    Debug.Log("Local");
            }
        }
    }
    /// <summary>
    /// ビデオチャットに使用する名前を送信する
    /// </summary>
    IEnumerator VideoChat_RawImage_Send(int device_num)
    {
        yield return new WaitForSeconds(0.5f);
        //ビデオチャットに使用する名前を受信する(今はコメントアウト)
        //m_photonView.RPC("VideoChat_RawImage_Receve",PhotonTargets.All, PhotonNetwork.player.NickName, device_num);
        m_photonView.RPC("VideoChat_RawImage_Receve", PhotonTargets.Others, PhotonNetwork.player.NickName, device_num);

    }
    /// <summary>
    /// ビデオチャットに使用する名前を受信する
    /// </summary>
    [PunRPC]
    private void VideoChat_RawImage_Receve(string player_name, int device_num)
    {
        player_name = player_name + "_" + device_num;
        Debug.Log("VideoChat_Here");
        rawimagename_list.Add(player_name);
        foreach(var obj in OPPS.panel_objs)
        {
            obj.GetComponent<OnlinePortPanel_Manager>().AddImage_DropdownIsVideoChat(player_name, video_sprite);
        }
    }
    /// <summary>
    /// ビデオチャットに使用する名前を送信する(後から来た人用）
    /// </summary>
    [PunRPC]
    public void PunRPC_VideoChat_RawImage_Send(int pn_id)
    {
        var pl = PhotonNetwork.playerList;
        for (int i = 0; i < pl.Length; i++)
        {
            if(pl[i].ID == pn_id)
            {
                for(int j = 0; j < webcam_length; j++)
                {
                    m_photonView.RPC("VideoChat_RawImage_Receve", pl[i], PhotonNetwork.player.NickName, j);
                }
                break;
            }
        }
    }
    /*
    /// <summary>
    /// ビデオチャットに使用する名前を受信する(後から来た人用）
    /// </summary>
    [PunRPC]
    private void PunRPC_VideoChat_RawImage_Recive(string player_name, int device_num)
    {
        player_name = player_name + "_" + device_num;

        FindObjectOfType<BackGroundChange>().AddImage_DropdownIsVideoChat(player_name, video_sprite);
        Debug.Log("ADDImagedropdown");

    }
    */
    /// <summary>
    /// ビデオチャットに使用する名前を送信を要求する(後から来た人用）
    /// Onlineのパネルが作成されてから呼び出す(OnlinePortPanelStates.cs参照)×
    /// BackGroundChangeを参考に
    /// </summary>
    public void CallOnlinePlayer_RawImage()
    {        
        //ウェブカメラを要求
        if (PhotonNetwork.connected)
        {
            m_photonView.RPC("PunRPC_VideoChat_RawImage_Send", PhotonTargets.Others, PhotonNetwork.player.ID);
        }        
    }

    /// <summary>
    /// rawimageを入れる
    /// </summary>
    /// <param name="number"></param>
    /// <param name="raw"></param>
    public void RawImageSet(int number,RawImage raw)
    {
        if (rawimage_dic.ContainsKey(number))
        {
            rawimage_dic[number] = raw;
        }
        else
        {
            rawimage_dic.Add(number, raw);
        }
    }

    /// <summary>
    /// 保存したプレイヤーにのみデータを送る
    /// </summary>
    private IEnumerator TextureByteSend(WebCamTexture _webcamtexture, int device_number)
    {

        Debug.Log("SendTextureByte : " + device_number);
        byte[] byte_data = Color32ArrayToByteArray(_webcamtexture.GetPixels32());
        m_photonView.RPC("PunRPC_TextureByteReceved", PhotonTargets.Others, byte_data, PhotonNetwork.player.ID, _webcamtexture.width, _webcamtexture.height, device_number);

        yield return null;
    }

    /// <summary>
    /// 保存したプレイヤーにのみデータを送る
    /// </summary>
    private async void TextureByteSend_Async(WebCamTexture _webcamtexture, int device_number)
    {
        byte[] byte_data = Color32ArrayToByteArray(_webcamtexture.GetPixels32());
        int w = _webcamtexture.width;
        int h = _webcamtexture.height;
        #if UNITY_WEBGL
        return;
        #endif
        await Task.Run(() =>
        {
            m_photonView.RPC("PunRPC_TextureByteReceved", PhotonTargets.Others, byte_data, PhotonNetwork.player.ID, w, h, device_number);
        }).ConfigureAwait(false);
    }

    public void PlayerID_Set(int playerid_devicenumber,int pinnumber_devicenumber)
    {
        if (!rawimage_number.ContainsKey(pinnumber_devicenumber))
        {
            rawimage_number.Add(pinnumber_devicenumber, playerid_devicenumber);
            sprite_device_number.Add(pinnumber_devicenumber);
            player_id_number.Add(playerid_devicenumber);

            Debug.Log("ID_Set");
        }
    }
    public void PlayerID_Remove(int player_id, int pinnumber_devicenumber)
    {
        if (rawimage_number.ContainsKey(pinnumber_devicenumber))
        {
            rawimage_number.Remove(pinnumber_devicenumber);
            player_id_number.RemoveAt(sprite_device_number.IndexOf(pinnumber_devicenumber));
            sprite_device_number.Remove(pinnumber_devicenumber);

            Debug.Log("ID_Remove");
        }
    }

    /// <summary>
    /// Color32 to byte
    /// </summary>
    /// <param name="colors">Color32[]</param>
    /// <returns></returns>
    private static byte[] Color32ArrayToByteArray(Color32[] colors)
    {
        unsafe
        {
            if (colors == null || colors.Length == 0)
                return null;

            var lengthOfColor32 = Marshal.SizeOf(typeof(Color32));
            var length = lengthOfColor32 * colors.Length;
            var bytes = new byte[length];

            GCHandle handle = default(GCHandle);
            try
            {
                handle = GCHandle.Alloc(colors, GCHandleType.Pinned);
                IntPtr ptr = handle.AddrOfPinnedObject();
                Marshal.Copy(ptr, bytes, 0, length);
            }
            finally
            {
                if (handle != default(GCHandle))
                    handle.Free();
            }

            return bytes;
        }

    }

    /// <summary>
    /// データ受け取りメソッド
    /// </summary>
    /// <param name="color32_bytedata"></param>
    /// <param name="player_id"></param>
    /// <param name="webcam_width"></param>
    /// <param name="webcam_height"></param>
    [PunRPC]
    private void PunRPC_TextureByteReceved(byte[]/*Color32[]*/ color32_bytedata, int player_id, int webcam_width, int webcam_height,int device_number)
    {
        Debug.Log("player_id" + player_id);
        int playerid_devicenumber = player_id * 10 + device_number;

        //受信するプレイヤーの情報だけ受け取る
        if (rawimage_number.ContainsValue(playerid_devicenumber))
        {
            Debug.Log("sprite_device_number[player_id_number.IndexOf(player_id)] % 10" + sprite_device_number[player_id_number.IndexOf(playerid_devicenumber)] % 10);
            Debug.Log("device_number" + device_number);
            unsafe
            {
                fixed (byte* p_byte = color32_bytedata)
                {


                }
            }

            if (device_number == sprite_device_number[player_id_number.IndexOf(playerid_devicenumber)] % 10)
            {
                int tex_num = color32_bytedata.Length / 4;
                int num = tex_num * 4;
                var c32 = new Color32[tex_num];
                Debug.Log("Length" + color32_bytedata.Length);
                Debug.Log("num" + num);

                //r,g,b,a
                for (int i = 0; i < num; i += 4)
                {
                    var c = new Color32(color32_bytedata[i + 0], color32_bytedata[i + 1], color32_bytedata[i + 2], color32_bytedata[i + 3]);
                    c32[i / 4] = c;
                }

                //Debug.Log("32_after:" + c32);
                EncodeVideoImage(c32, playerid_devicenumber, webcam_width, webcam_height);
            }
        }
    }

    /// <summary>
    /// ネットから取得したWebカメラデータをテクスチャにエンコードする
    /// </summary>
    /// <param name="c32"></param>
    private void EncodeVideoImage(Color32[] c32, int id_devicenum, int w, int h)
    {
        //Texture2D
        var tex_2d = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex_2d.SetPixels32(c32);
        tex_2d.Apply();
        //各パネルへ分岐させる
        var value = rawimage_number.Values.ToList();
        var key = rawimage_number.Keys.ToList();
        var panel_num = (key[value.IndexOf(id_devicenum)] / 10);
        if(panel_num != 9)
        {
            //各パネル
            //リサイズ
            if (w < h)
            {
                var s = (float)w / h;
                rawimage_dic[panel_num].gameObject.transform.localScale = new Vector3(0.8f * s, 0.8f, 1f);
            }
            else
            {
                var s = (float)h / w;
                rawimage_dic[panel_num].gameObject.transform.localScale = new Vector3(0.8f, 0.8f * s, 1f);
            }
        }
        else
        {
            //背景
            var rawimage_rt = rawimage_dic[panel_num].gameObject.GetComponent<RectTransform>();
            var rawimage_vec = new Vector3(1.0f, 1.0f, 1.0f);
            //取得した画像の解像度に合うようにテクスチャサイズを変更
            var parent_obj_size = rawimage_rt.sizeDelta;
            float x = w / parent_obj_size.x;
            float y = h / parent_obj_size.y;
            rawimage_rt.localScale = new Vector3(rawimage_vec.x * x, rawimage_vec.y * y, 1f);
            rawimage_vec = rawimage_rt.localScale;
            //画面に合わせて拡大及び縮小
            float arc_x = parent_obj_size.x / w;
            float arc_y = parent_obj_size.y / h;
            float arc_s;
            if (arc_x < arc_y)
                arc_s = arc_x;
            else
                arc_s = arc_y;
            rawimage_rt.localScale = new Vector3(rawimage_vec.x * arc_s, rawimage_vec.y * arc_s, 1f);
        }
        //セット
        rawimage_dic[panel_num].texture = tex_2d;

        //var sp = Sprite.Create(tex_2d, new Rect(0, 0, w, h), Vector2.zero);
        //test_image.texture = tex_2d;
        //test_image.SetNativeSize();
    }

    void OnConnectionFail(DisconnectCause cause)
    {
        Debug.Log("Disconected: " + cause.ToString());
    }

    #region<Local/Onlineの背景で使用する>
    /// <summary>
    /// ウェブカメラのオンオフ
    /// </summary>
    /// <param name="camera_num">デバイス番号</param>
    /// <param name="cam_on">オンオフどっち</param>
    /// <returns></returns>
    public WebCamTexture LocalWebCamera(int camera_num, bool cam_on, int pin_number)
    {
        if (!count_usewebcam_texture.ContainsKey(camera_num))
            count_usewebcam_texture.Add(camera_num, new List<int>());

        if (cam_on)
        {
            try
            {
               count_usewebcam_texture[camera_num].Add(pin_number);
                if (!webcamtexture_list[camera_num].isPlaying)
                    webcamtexture_list[camera_num].Play();
                Debug.Log("WebCamera_Sets:" + webcamtexture_list[camera_num].width + ":" + webcamtexture_list[camera_num].height);
                Debug.Log("WebCam_Request:" + webcamtexture_list[camera_num].requestedWidth + ":" + webcamtexture_list[camera_num].requestedHeight + " fps:" + webcamtexture_list[camera_num].requestedFPS);
                //webcamtexture_list[camera_num].height = 1280;
                //webcamtexture_list[camera_num].width = 720;
                webcamtexture_list[camera_num].anisoLevel = 1;
                Debug.Log("webcamtexture_list[camera_num].texelSize" + webcamtexture_list[camera_num].texelSize);
                Debug.Log("webcamtexture_list[camera_num].dimention" + webcamtexture_list[camera_num].dimension);
                Debug.Log("webcamtexture_list[camera_num].mipmapcount" + webcamtexture_list[camera_num].mipmapCount);
                Debug.Log("webcamtexture_list[camera_num].mipMapBias" + webcamtexture_list[camera_num].mipMapBias);
                //補完してして指定サイズに拡大or縮小
                return webcamtexture_list[camera_num];
            }
            catch (Exception e)
            {
                Debug.Log("Webcam_Error: " + e);
                return null;
            }

        }
        else
        {
            try
            {
                if (count_usewebcam_texture[camera_num].Contains(pin_number))
                    count_usewebcam_texture[camera_num].Remove(pin_number);
                if(count_usewebcam_texture[camera_num].Count == 0)
                {
                    if (PhotonNetwork.connected)
                    {
                        if (webcamdevices_list.Count != 0)
                        {
                            if (webcamtexture_list[camera_num].isPlaying)
                                webcamtexture_list[camera_num].Stop();
                            Debug.Log("WebCamera_Sets:" + webcamtexture_list[camera_num].width + ":" + webcamtexture_list[camera_num].height);
                            Debug.Log("webcamtexture_list[camera_num].isPlaying" + webcamtexture_list[camera_num].isPlaying);
                        }
                    }
                    else
                    {
                        if(webcamdevices_list.Count != 0)
                        {
                            if (webcamtexture_list[camera_num].isPlaying)
                                webcamtexture_list[camera_num].Stop();
                            Debug.Log("WebCamera_Sets:" + webcamtexture_list[camera_num].width + ":" + webcamtexture_list[camera_num].height);

                        }
                    }
                }
                return null;
            }
            catch (IndexOutOfRangeException e)
            {
                Debug.Log("NOTFOUND: " + e);
                return null;
            }
            catch(ArgumentNullException e)
            {
                Debug.Log("NULL: " + e);
                return null;
            }
        }
    }
    #endregion

    private void OnApplicationQuit()
    {
        foreach(var cam in webcamtexture_list)
        {
            if (cam != null && cam.isPlaying)
            {
                cam.Stop();
                Destroy(cam);
            }
        }
    }

    /// <summary>
    /// 有効シーン内から呼び出せ
    /// </summary>
    public static void SceneUnloaded()
    {
        foreach (var cam in webcamtexture_list)
        {
            if (cam != null)
            {
                cam.Stop();
                Destroy(cam);
            }
        }
        Debug.Log("webcam_end");
    }

}
