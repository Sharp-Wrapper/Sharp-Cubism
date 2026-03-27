namespace Sharp_Cubism.Framework;

public interface ICubismAllocator
{
    nint Allocate(csmSizeType size);

    void Deallocate(nint address);

    nint AllocateAligned(csmSizeType size, csmUint32 alignment);

    void DeallocateAligned(nint address);
}
