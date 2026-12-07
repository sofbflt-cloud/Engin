# Engin — Vehicle & Engine Library for Unity

مكتبة أصول مركبات ومحركات ثلاثية الأبعاد، مع متحكم صوت محرك يتغير بحسب عدد دورات المحرك (RPM).

## ما الذي يتضمنه المستودع؟

- نماذج ثلاثية الأبعاد بصيغة GLB لمحرك سيارة، ومحرك ديزل بحري، وشاحن توربيني، ومحرك ديزل Inline-6.
- أرشيفات ZIP لمجموعات أصول ومشاريع وأدوات مساعدة.
- نسخة من glTFast وأداة VehicleNoiseSynthesizer ضمن الأرشيفات المرفوعة.
- سكربت Unity لتشغيل صوت محرك أساسي، مع طبقات صوت اختيارية تتبدل حسب RPM والحمل.

## التثبيت في Unity

1. افتح Unity ثم **Window → Package Manager**.
2. اضغط **+ → Add package from git URL**.
3. أدخل عنوان المستودع:

   `https://github.com/sofbflt-cloud/Engin.git#main`

4. بعد تثبيت الحزمة، ستجد المتحكم في:
   **Add Component → Engin → Vehicle Audio → Engine Audio Controller**

> يتطلب تثبيت الحزمة اتصالًا بالإنترنت. إذا أردت العمل دون اتصال، نزّل المستودع كاملًا ثم انسخ مجلد `Runtime` وملفات النماذج التي تحتاجها إلى مشروع Unity.

## استخدام متحكم صوت المحرك

1. أضف مكوّن **EngineAudioController** إلى كائن المحرك أو السيارة.
2. أنشئ AudioSource للصوت الأساسي، وضع فيه تسجيل محرك مستمرًا وقابلًا للتكرار (Loop)، ثم اربطه بحقل **Base Loop**.
3. اختياريًا، أضف AudioSource لتسجيلات الخمول والمتوسط والدورات العالية، واربطها بالحقول **Idle Layer / Mid Layer / High Layer**.
4. اجعل مقاطع AudioSource حلقات صوتية سلسة، وفعّل إعدادات الاستيراد المناسبة للصوت في Unity.
5. اربط RPM والحمل بمحاكاة المحرك لديك عبر:

```csharp
engineAudio.SetEngineState(engineRPM, engineLoad01);
```

حيث `engineRPM` قيمة دورات المحرك الفعلية، و`engineLoad01` قيمة بين 0 و1. ويمكن تحديثهما منفصلين عبر `SetRPM` و`SetLoad`.

### مثال ربط داخل سكربت المحرك

```csharp
using UnityEngine;
using Engin.VehicleAudio;

public class VehicleEngine : MonoBehaviour
{
    [SerializeField] private EngineAudioController engineAudio;
    [SerializeField] private float rpm = 900f;
    [SerializeField, Range(0f, 1f)] private float load01;

    private void Update()
    {
        // استبدل هاتين القيمتين بقيم محاكاة المحرك الفعلية.
        engineAudio.SetEngineState(rpm, load01);
    }
}
```

## استيراد نماذج GLB

ملفات GLB موجودة في جذر المستودع. لاستيرادها داخل Unity استخدم مستورد glTF متوافقًا مثل **glTFast**. الأرشيف `com.unity.cloud.gltfast-main.zip` مرفق كنسخة مصدرية؛ لا تفترض أن وجود الأرشيف وحده يعني أن الحزمة قد ثُبّتت. راجع تعليمات glTFast وإصدار Unity لديك قبل تثبيته.

## ملاحظات مهمة

- المتحكم البرمجي لا يتضمن تسجيلات صوتية؛ يجب تعيين ملفات صوت مرخصة لديك في حقول AudioSource.
- ملفات ZIP تُفك خارج Unity أو تُستورد حسب محتواها بعد مراجعة تراخيصها.
- لم تُغيّر أسماء أو امتدادات الملفات الأصلية. الملفان `car-engine.fbx.txt` و`v8-engine.fbx.txt` لا تعتبرهما Unity تلقائيًا ملفي FBX بسبب امتداد `.txt`; تحقّق من ترويسة الملف ومحتواه قبل تغيير الامتداد.
- راجع [ASSET-LICENSES.md](ASSET-LICENSES.md) قبل استخدام أي أصل، خصوصًا في المشاريع التجارية.

## هيكل الحزمة

```text
Engin/
├── Runtime/
│   └── EngineAudioController.cs
├── Documentation~/
│   └── INSTALLATION.md
├── package.json
├── ASSET-LICENSES.md
└── ملفات النماذج والأرشيفات الأصلية
```
