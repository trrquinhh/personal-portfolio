using Newtonsoft.Json;

namespace _87252020341_DuongNgocTrucQuynh.Extension;

public static class SessionExtensions
{
    public static void Set<T>(this ISession session, string key, T value)
    //Set<T>: Chuyển dữ liệu thành JSON và lưu vào Session.
    {
        session.SetString(key, JsonConvert.SerializeObject(
            value,
            Formatting.Indented,
            new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                //ReferenceLoopHandling.Ignore: Tránh lỗi vòng lặp tham chiếu khi chuyển đối tượng thành JSON.
            }));
    }

    public static T Get<T>(this ISession session, string key)
    //Get<T>: Đọc dữ liệu JSON từ Session và chuyển về đối tượng ban đầu.
    {
        var value = session.GetString(key);

        return value == null
            ? Activator.CreateInstance<T>()
            : JsonConvert.DeserializeObject<T>(value);
    }
}
