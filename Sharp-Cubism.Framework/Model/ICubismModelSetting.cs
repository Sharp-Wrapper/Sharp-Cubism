namespace Sharp_Cubism.Framework;

public interface ICubismModelSetting
{
    csmInt32 GetEyeBlinkParameterCount();

    CubismIdHandle GetEyeBlinkParameterId(csmInt32 index);
}
