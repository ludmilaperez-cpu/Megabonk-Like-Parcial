//using Unity.Notifications.Android;
//using UnityEngine;

//public class MobileNotification : MonoBehaviour
//{
//    int randomNotification;
//    public float hoursToDisplayThis;
//    public int id;

//    private void OnEnable()
//    {
//        AndroidNotificationCenter.CancelDisplayedNotification(id);
//    }

//    private void OnApplicationQuit()
//    {
//        TriggerMobileNotification();
//    }

//    void TriggerMobileNotification()
//    {
//        AndroidNotificationCenter.CancelDisplayedNotification(id);

//        var channel = new AndroidNotificationChannel()
//        {
//            Id = "channel_id",
//            Name = "Notifications Channel",
//            Importance = Importance.Default,
//            Description = "Reminder notifications",
//        };

//        AndroidNotificationCenter.RegisterNotificationChannel(channel);

//        randomNotification = Random.Range(1, 5);

//        var notification = new AndroidNotification();

//        switch (randomNotification)
//        {
//            case 1:
//                notification.Title = "Hola, ¿sigues ahí?";
//                notification.Text = "Ven a matar bichos. Sin ti no podemos ganar.";

//                break;
//            case 2:
//                notification.Title = "Hola, ¿sigues ahí?";
//                notification.Text = "¿Ya agarraste tus logins? Te esperan recompensas buenas.";
//                break;
//            case 3:
//                notification.Title = "Hola, ¿sigues ahí?";
//                notification.Text = "Tus aliados esperan con ansias tu regreso.";
//                break;
//            case 4:
//                notification.Title = "Hola, ¿sigues ahí?";
//                notification.Text = "Ozone ha invadido nuestro mundo. Eres el único que puede detenerlo.";
//                break;
//        }

//        notification.FireTime = System.DateTime.Now.AddHours(hoursToDisplayThis);

//        id = AndroidNotificationCenter.SendNotification(notification, "channel_id");

//        if (AndroidNotificationCenter.CheckScheduledNotificationStatus(id) == NotificationStatus.Scheduled)
//        {
//            AndroidNotificationCenter.CancelNotification(id);
//            AndroidNotificationCenter.SendNotification(notification, "channel_id");
//        }
//    }
//}
