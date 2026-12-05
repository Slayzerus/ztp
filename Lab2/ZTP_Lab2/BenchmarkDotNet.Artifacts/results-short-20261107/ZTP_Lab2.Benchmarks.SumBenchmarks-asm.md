## .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4 (Job: ShortRun(IterationCount=3, LaunchCount=1, WarmupCount=3))

```assembly
; ZTP_Lab2.Benchmarks.SumBenchmarks.Linq()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       lea       rbp,[rsp+40]
       mov       rbx,[rcx+8]
       test      rbx,rbx
       je        near ptr M00_L15
       mov       rcx,offset MT_System.Int32[]
       cmp       [rbx],rcx
       je        near ptr M00_L07
       mov       rcx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rbx],rcx
       je        near ptr M00_L06
       xor       esi,esi
       mov       edi,[rbx+8]
       test      edi,edi
       je        short M00_L01
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       mov       edx,edi
       call      qword ptr [7FFF1099CB58]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
M00_L00:
       jmp       short M00_L05
M00_L01:
       test      byte ptr [7FFF10A04680],1
       je        near ptr M00_L23
M00_L02:
       mov       rcx,27659801510
       mov       r14,[rcx]
       jmp       short M00_L00
M00_L03:
       mov       [r14+8],ecx
M00_L04:
       mov       ecx,[r14+8]
       mov       eax,[r14+0C]
       cmp       ecx,eax
       jae       near ptr M00_L24
       mov       rax,[r14+10]
       cmp       ecx,[rax+8]
       jae       near ptr M00_L25
       add       esi,[rax+rcx*4+10]
       jo        near ptr M00_L26
M00_L05:
       mov       ecx,[r14+8]
       inc       ecx
       mov       eax,[r14+0C]
       cmp       ecx,eax
       jb        short M00_L03
       mov       [r14+8],eax
       xor       ecx,ecx
       jne       short M00_L04
       mov       eax,esi
       jmp       near ptr M00_L14
M00_L06:
       mov       eax,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],eax
       jb        near ptr M00_L16
       add       rcx,10
       jmp       short M00_L08
M00_L07:
       lea       rcx,[rbx+10]
       mov       eax,[rbx+8]
M00_L08:
       cmp       eax,20
       jl        near ptr M00_L20
       mov       eax,eax
       vxorps    ymm0,ymm0,ymm0
       vbroadcastss ymm1,dword ptr [7FFF105FCD78]
       xor       edx,edx
       lea       r8,[rax-20]
M00_L09:
       vmovups   ymm2,[rcx+rdx*4]
       vpaddd    ymm3,ymm2,ymm0
       vpxor     ymm2,ymm2,ymm3
       vpternlogd ymm0,ymm2,ymm3,48
       vmovups   ymm2,[rcx+rdx*4+20]
       vpaddd    ymm4,ymm2,ymm3
       vpxor     ymm2,ymm2,ymm4
       vpternlogd ymm3,ymm2,ymm4,48
       vpor      ymm0,ymm3,ymm0
       vmovups   ymm2,[rcx+rdx*4+40]
       vpaddd    ymm3,ymm2,ymm4
       vpxor     ymm2,ymm2,ymm3
       vpternlogd ymm4,ymm2,ymm3,48
       vpor      ymm0,ymm4,ymm0
       vmovups   ymm2,[rcx+rdx*4+60]
       vpaddd    ymm4,ymm2,ymm3
       vpxor     ymm2,ymm2,ymm4
       vpternlogd ymm3,ymm2,ymm4,48
       vpternlogd ymm0,ymm3,ymm1,0A8
       vptest    ymm0,ymm0
       jne       near ptr M00_L19
       add       rdx,20
       cmp       rdx,r8
       vmovaps   ymm0,ymm4
       jb        short M00_L09
       lea       r8,[rax-8]
       cmp       rdx,r8
       jb        near ptr M00_L17
M00_L10:
       vmovd     r8d,xmm0
       vmovaps   ymm1,ymm0
       vpextrd   r10d,xmm1,1
       add       r8d,r10d
       jo        near ptr M00_L26
       vmovaps   ymm1,ymm0
       vpextrd   r10d,xmm1,2
       add       r10d,r8d
       jo        near ptr M00_L26
       mov       r8d,r10d
       vmovaps   ymm1,ymm0
       vpextrd   r10d,xmm1,3
       add       r10d,r8d
       jo        near ptr M00_L26
       mov       r8d,r10d
       vextracti128 xmm1,ymm0,1
       vmovd     r10d,xmm1
       add       r10d,r8d
       jo        near ptr M00_L26
       mov       r8d,r10d
       vextracti128 xmm1,ymm0,1
       vpextrd   r10d,xmm1,1
       add       r10d,r8d
       jo        near ptr M00_L26
       mov       r8d,r10d
       vextracti128 xmm1,ymm0,1
       vpextrd   r10d,xmm1,2
       add       r10d,r8d
       jo        near ptr M00_L26
       mov       r8d,r10d
       vextracti128 xmm0,ymm0,1
       vpextrd   r10d,xmm0,3
       add       r10d,r8d
       jo        near ptr M00_L26
       mov       r8d,r10d
       cmp       rdx,rax
       jae       short M00_L12
M00_L11:
       add       r8d,[rcx+rdx*4]
       jo        near ptr M00_L26
       inc       rdx
       cmp       rdx,rax
       jb        short M00_L11
M00_L12:
       mov       ebx,r8d
M00_L13:
       mov       eax,ebx
M00_L14:
       vzeroupper
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L15:
       mov       ecx,11
       call      qword ptr [7FFF107A7E58]
       int       3
M00_L16:
       call      qword ptr [7FFF107A7A08]
       int       3
M00_L17:
       vxorps    ymm2,ymm2,ymm2
M00_L18:
       vmovups   ymm3,[rcx+rdx*4]
       vpaddd    ymm4,ymm0,ymm3
       vpxor     ymm3,ymm4,ymm3
       vpternlogd ymm0,ymm3,ymm4,48
       vpor      ymm2,ymm0,ymm2
       vmovaps   ymm0,ymm4
       add       rdx,8
       cmp       rdx,r8
       jb        short M00_L18
       vptest    ymm1,ymm2
       je        near ptr M00_L10
M00_L19:
       call      qword ptr [7FFF10996760]
       int       3
M00_L20:
       xor       edx,edx
       xor       r8d,r8d
       jmp       short M00_L22
M00_L21:
       add       edx,[rcx+r8*4]
       jo        short M00_L26
       inc       r8d
M00_L22:
       cmp       r8d,eax
       jl        short M00_L21
       mov       ebx,edx
       jmp       short M00_L13
M00_L23:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L02
M00_L24:
       call      qword ptr [7FFF1099CB70]
       int       3
M00_L25:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L26:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 759
```
```assembly
; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       mov       dword ptr [rcx+8],0FFFFFFFF
       mov       [rcx+0C],edx
       ret
; Total bytes of code 11
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M02_L00
       ret
M02_L00:
       jmp       qword ptr [7FFF10585C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rcx,rbx
       call      qword ptr [7FFED1C64D70]; Precode of System.Runtime.CompilerServices.InitHelpers.InitClassSlow(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rbx+20]
       mov       rax,[rax-18]
       mov       [rsp+28],rax
       mov       rax,[rsp+28]
       and       rax,0FFFFFFFFFFFFFFFE
       xor       ecx,ecx
       mov       [rsp+28],rcx
       add       rsp,30
       pop       rbx
       ret
; Total bytes of code 59
```

## .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4 (Job: ShortRun(IterationCount=3, LaunchCount=1, WarmupCount=3))

```assembly
; ZTP_Lab2.Benchmarks.SumBenchmarks.Scalar()
       mov       rax,[rcx+8]
       xor       ecx,ecx
       mov       edx,[rax+8]
       test      edx,edx
       jle       short M00_L01
       add       rax,10
M00_L00:
       add       ecx,[rax]
       add       rax,4
       dec       edx
       jne       short M00_L00
M00_L01:
       mov       eax,ecx
       ret
; Total bytes of code 30
```

## .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4 (Job: ShortRun(IterationCount=3, LaunchCount=1, WarmupCount=3))

```assembly
; ZTP_Lab2.Benchmarks.SumBenchmarks.VectorT()
       mov       rax,[rcx+8]
       lea       rcx,[rax+10]
       mov       edx,[rax+8]
       xor       r8d,r8d
       vxorps    ymm0,ymm0,ymm0
       lea       r10d,[rdx-8]
       test      r10d,r10d
       jl        short M00_L01
       nop       dword ptr [rax+rax]
M00_L00:
       movsxd    r9,r8d
       vpaddd    ymm0,ymm0,[rcx+r9*4]
       add       r8d,8
       cmp       r8d,r10d
       jle       short M00_L00
M00_L01:
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddd    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddd    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,4
       vpaddd    xmm0,xmm1,xmm0
       vmovd     ecx,xmm0
       cmp       r8d,edx
       jl        short M00_L03
M00_L02:
       mov       eax,ecx
       vzeroupper
       ret
M00_L03:
       mov       r10d,r8d
       add       ecx,[rax+r10*4+10]
       inc       r8d
       cmp       r8d,edx
       jl        short M00_L03
       jmp       short M00_L02
; Total bytes of code 115
```

## .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4 (Job: ShortRun(IterationCount=3, LaunchCount=1, WarmupCount=3))

```assembly
; ZTP_Lab2.Benchmarks.SumBenchmarks.VectorTUnrolled()
       mov       rax,[rcx+8]
       lea       rcx,[rax+10]
       mov       edx,[rax+8]
       xor       r8d,r8d
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       mov       r10d,edx
       sub       r10d,20
       js        short M00_L01
M00_L00:
       movsxd    r9,r8d
       vpaddd    ymm0,ymm0,[rcx+r9*4]
       lea       r9d,[r8+8]
       movsxd    r9,r9d
       vpaddd    ymm1,ymm1,[rcx+r9*4]
       lea       r9d,[r8+10]
       movsxd    r9,r9d
       vpaddd    ymm2,ymm2,[rcx+r9*4]
       lea       r9d,[r8+18]
       movsxd    r9,r9d
       vpaddd    ymm3,ymm3,[rcx+r9*4]
       add       r8d,20
       cmp       r10d,r8d
       jge       short M00_L00
M00_L01:
       mov       r10d,edx
       sub       r10d,8
       cmp       r10d,r8d
       jl        short M00_L03
M00_L02:
       movsxd    r9,r8d
       vpaddd    ymm0,ymm0,[rcx+r9*4]
       add       r8d,8
       cmp       r10d,r8d
       jge       short M00_L02
M00_L03:
       vpaddd    ymm0,ymm0,ymm1
       vpaddd    ymm1,ymm2,ymm3
       vpaddd    ymm0,ymm1,ymm0
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddd    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddd    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,4
       vpaddd    xmm0,xmm1,xmm0
       vmovd     ecx,xmm0
       cmp       r8d,edx
       jl        short M00_L05
M00_L04:
       mov       eax,ecx
       vzeroupper
       ret
M00_L05:
       mov       r10d,r8d
       add       ecx,[rax+r10*4+10]
       inc       r8d
       cmp       r8d,edx
       jl        short M00_L05
       jmp       short M00_L04
; Total bytes of code 203
```

## .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4 (Job: ShortRun(IterationCount=3, LaunchCount=1, WarmupCount=3))

```assembly
; ZTP_Lab2.Benchmarks.SumBenchmarks.Avx2()
       mov       rax,[rcx+8]
       lea       rcx,[rax+10]
       mov       edx,[rax+8]
       xor       r8d,r8d
       vxorps    ymm0,ymm0,ymm0
       lea       r10d,[rdx-8]
       test      r10d,r10d
       jl        short M00_L01
       nop       dword ptr [rax+rax]
M00_L00:
       movsxd    r9,r8d
       vpaddd    ymm0,ymm0,[rcx+r9*4]
       add       r8d,8
       cmp       r8d,r10d
       jle       short M00_L00
M00_L01:
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddd    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddd    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,4
       vpaddd    xmm0,xmm1,xmm0
       vmovd     ecx,xmm0
       cmp       r8d,edx
       jl        short M00_L03
M00_L02:
       mov       eax,ecx
       vzeroupper
       ret
M00_L03:
       mov       r10d,r8d
       add       ecx,[rax+r10*4+10]
       inc       r8d
       cmp       r8d,edx
       jl        short M00_L03
       jmp       short M00_L02
; Total bytes of code 115
```

## .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4 (Job: ShortRun(IterationCount=3, LaunchCount=1, WarmupCount=3))

```assembly
; ZTP_Lab2.Benchmarks.SumBenchmarks.Avx512()
       mov       rax,[rcx+8]
       lea       rcx,[rax+10]
       mov       edx,[rax+8]
       xor       r8d,r8d
       vxorps    ymm0,ymm0,ymm0
       lea       r10d,[rdx-10]
       test      r10d,r10d
       jl        short M00_L01
       nop       dword ptr [rax+rax]
M00_L00:
       movsxd    r9,r8d
       vpaddd    zmm0,zmm0,[rcx+r9*4]
       add       r8d,10
       cmp       r8d,r10d
       jle       short M00_L00
M00_L01:
       vmovaps   zmm1,zmm0
       vextracti32x8 ymm0,zmm0,1
       vpaddd    ymm0,ymm0,ymm1
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddd    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddd    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,4
       vpaddd    xmm0,xmm1,xmm0
       vmovd     ecx,xmm0
       cmp       r8d,edx
       jge       short M00_L03
       test      r8d,r8d
       jl        short M00_L04
       nop       dword ptr [rax]
       nop       dword ptr [rax]
M00_L02:
       mov       r10d,r8d
       add       ecx,[rax+r10*4+10]
       inc       r8d
       cmp       r8d,edx
       jl        short M00_L02
M00_L03:
       mov       eax,ecx
       vzeroupper
       ret
M00_L04:
       mov       r10d,r8d
       add       ecx,[rax+r10*4+10]
       inc       r8d
       cmp       r8d,edx
       jl        short M00_L04
       jmp       short M00_L03
; Total bytes of code 168
```

## .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4 (Job: ShortRun(IterationCount=3, LaunchCount=1, WarmupCount=3))

```assembly
; ZTP_Lab2.Benchmarks.SumBenchmarks.Linq()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       lea       rbp,[rsp+40]
       mov       rbx,[rcx+8]
       test      rbx,rbx
       je        near ptr M00_L17
       mov       rcx,offset MT_System.Int32[]
       cmp       [rbx],rcx
       je        near ptr M00_L08
       mov       rcx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rbx],rcx
       je        near ptr M00_L07
       xor       esi,esi
       mov       edi,[rbx+8]
       test      edi,edi
       je        short M00_L01
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       mov       edx,edi
       call      qword ptr [7FFF109ACB70]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
M00_L00:
       jmp       short M00_L05
M00_L01:
       test      byte ptr [7FFF109E4C88],1
       je        near ptr M00_L22
M00_L02:
       mov       rcx,19F12C01518
       mov       r14,[rcx]
       jmp       short M00_L00
       xchg      ax,ax
M00_L03:
       mov       [r14+8],ecx
M00_L04:
       mov       ecx,[r14+8]
       mov       eax,[r14+0C]
       cmp       ecx,eax
       jae       near ptr M00_L23
       mov       rax,[r14+10]
       cmp       ecx,[rax+8]
       jae       near ptr M00_L24
       add       esi,[rax+rcx*4+10]
       jo        near ptr M00_L25
M00_L05:
       mov       ecx,[r14+8]
       inc       ecx
       mov       eax,[r14+0C]
       cmp       ecx,eax
       jb        short M00_L03
       mov       [r14+8],eax
       xor       ecx,ecx
       jne       short M00_L04
       mov       eax,esi
M00_L06:
       vzeroupper
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L07:
       mov       eax,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],eax
       jb        near ptr M00_L18
       add       rcx,10
       jmp       short M00_L09
M00_L08:
       lea       rcx,[rbx+10]
       mov       eax,[rbx+8]
M00_L09:
       cmp       eax,20
       jl        near ptr M00_L19
       mov       eax,eax
       vxorps    ymm0,ymm0,ymm0
       vbroadcastss ymm1,dword ptr [7FFF105FCD10]
       xor       edx,edx
       lea       r8,[rax-20]
M00_L10:
       vmovups   ymm2,[rcx+rdx*4]
       vpaddd    ymm3,ymm2,ymm0
       vpxor     ymm2,ymm2,ymm3
       vpternlogd ymm0,ymm2,ymm3,48
       vmovups   ymm2,[rcx+rdx*4+20]
       vpaddd    ymm4,ymm2,ymm3
       vpxor     ymm2,ymm2,ymm4
       vpternlogd ymm3,ymm2,ymm4,48
       vpor      ymm0,ymm3,ymm0
       vmovups   ymm2,[rcx+rdx*4+40]
       vpaddd    ymm3,ymm2,ymm4
       vpxor     ymm2,ymm2,ymm3
       vpternlogd ymm4,ymm2,ymm3,48
       vpor      ymm0,ymm4,ymm0
       vmovups   ymm2,[rcx+rdx*4+60]
       vpaddd    ymm4,ymm2,ymm3
       vpxor     ymm2,ymm2,ymm4
       vpternlogd ymm3,ymm2,ymm4,48
       vpternlogd ymm0,ymm3,ymm1,0A8
       vptest    ymm0,ymm0
       jne       near ptr M00_L16
       add       rdx,20
       cmp       rdx,r8
       vmovaps   ymm0,ymm4
       jb        short M00_L10
       lea       r8,[rax-8]
       cmp       rdx,r8
       jae       short M00_L12
       vxorps    ymm2,ymm2,ymm2
M00_L11:
       vmovups   ymm3,[rcx+rdx*4]
       vpaddd    ymm4,ymm0,ymm3
       vpxor     ymm3,ymm4,ymm3
       vpternlogd ymm0,ymm3,ymm4,48
       vpor      ymm2,ymm0,ymm2
       vmovaps   ymm0,ymm4
       add       rdx,8
       cmp       rdx,r8
       jb        short M00_L11
       vptest    ymm1,ymm2
       jne       near ptr M00_L16
M00_L12:
       vmovd     r8d,xmm0
       vmovaps   ymm1,ymm0
       vpextrd   r10d,xmm1,1
       add       r8d,r10d
       jo        near ptr M00_L25
       vmovaps   ymm1,ymm0
       vpextrd   r10d,xmm1,2
       add       r10d,r8d
       jo        near ptr M00_L25
       mov       r8d,r10d
       vmovaps   ymm1,ymm0
       vpextrd   r10d,xmm1,3
       add       r10d,r8d
       jo        near ptr M00_L25
       mov       r8d,r10d
       vextracti128 xmm1,ymm0,1
       vmovd     r10d,xmm1
       add       r10d,r8d
       jo        near ptr M00_L25
       mov       r8d,r10d
       vextracti128 xmm1,ymm0,1
       vpextrd   r10d,xmm1,1
       add       r10d,r8d
       jo        near ptr M00_L25
       mov       r8d,r10d
       vextracti128 xmm1,ymm0,1
       vpextrd   r10d,xmm1,2
       add       r10d,r8d
       jo        near ptr M00_L25
       mov       r8d,r10d
       vextracti128 xmm0,ymm0,1
       vpextrd   r10d,xmm0,3
       add       r10d,r8d
       jo        short M00_L25
       mov       r8d,r10d
       cmp       rdx,rax
       jae       short M00_L14
M00_L13:
       add       r8d,[rcx+rdx*4]
       jo        short M00_L25
       inc       rdx
       cmp       rdx,rax
       jb        short M00_L13
M00_L14:
       mov       ebx,r8d
M00_L15:
       mov       eax,ebx
       jmp       near ptr M00_L06
M00_L16:
       call      qword ptr [7FFF109A6778]
       int       3
M00_L17:
       mov       ecx,11
       call      qword ptr [7FFF107A7E58]
       int       3
M00_L18:
       call      qword ptr [7FFF107A7A08]
       int       3
M00_L19:
       xor       edx,edx
       xor       r8d,r8d
       jmp       short M00_L21
M00_L20:
       add       edx,[rcx+r8*4]
       jo        short M00_L25
       inc       r8d
M00_L21:
       cmp       r8d,eax
       jl        short M00_L20
       mov       ebx,edx
       jmp       short M00_L15
M00_L22:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFF10585728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L02
M00_L23:
       call      qword ptr [7FFF109ACB88]
       int       3
M00_L24:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L25:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 750
```
```assembly
; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       mov       dword ptr [rcx+8],0FFFFFFFF
       mov       [rcx+0C],edx
       ret
; Total bytes of code 11
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M02_L00
       ret
M02_L00:
       jmp       qword ptr [7FFF10585C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rcx,rbx
       call      qword ptr [7FFED1C64D70]; Precode of System.Runtime.CompilerServices.InitHelpers.InitClassSlow(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rbx+20]
       mov       rax,[rax-18]
       mov       [rsp+28],rax
       mov       rax,[rsp+28]
       and       rax,0FFFFFFFFFFFFFFFE
       xor       ecx,ecx
       mov       [rsp+28],rcx
       add       rsp,30
       pop       rbx
       ret
; Total bytes of code 59
```

## .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4 (Job: ShortRun(IterationCount=3, LaunchCount=1, WarmupCount=3))

```assembly
; ZTP_Lab2.Benchmarks.SumBenchmarks.Scalar()
       mov       rax,[rcx+8]
       xor       ecx,ecx
       mov       edx,[rax+8]
       test      edx,edx
       jle       short M00_L01
       add       rax,10
M00_L00:
       add       ecx,[rax]
       add       rax,4
       dec       edx
       jne       short M00_L00
M00_L01:
       mov       eax,ecx
       ret
; Total bytes of code 30
```

## .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4 (Job: ShortRun(IterationCount=3, LaunchCount=1, WarmupCount=3))

```assembly
; ZTP_Lab2.Benchmarks.SumBenchmarks.VectorT()
       mov       rax,[rcx+8]
       lea       rcx,[rax+10]
       mov       edx,[rax+8]
       xor       r8d,r8d
       vxorps    ymm0,ymm0,ymm0
       lea       r10d,[rdx-8]
       test      r10d,r10d
       jl        short M00_L01
       nop       dword ptr [rax+rax]
M00_L00:
       movsxd    r9,r8d
       vpaddd    ymm0,ymm0,[rcx+r9*4]
       add       r8d,8
       cmp       r8d,r10d
       jle       short M00_L00
M00_L01:
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddd    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddd    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,4
       vpaddd    xmm0,xmm1,xmm0
       vmovd     ecx,xmm0
       cmp       r8d,edx
       jge       short M00_L03
       test      r8d,r8d
       jl        short M00_L04
M00_L02:
       mov       r10d,r8d
       add       ecx,[rax+r10*4+10]
       inc       r8d
       cmp       r8d,edx
       jl        short M00_L02
M00_L03:
       mov       eax,ecx
       vzeroupper
       ret
M00_L04:
       mov       r10d,r8d
       add       ecx,[rax+r10*4+10]
       inc       r8d
       cmp       r8d,edx
       jl        short M00_L04
       jmp       short M00_L03
; Total bytes of code 136
```

## .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4 (Job: ShortRun(IterationCount=3, LaunchCount=1, WarmupCount=3))

```assembly
; ZTP_Lab2.Benchmarks.SumBenchmarks.VectorTUnrolled()
       mov       rax,[rcx+8]
       lea       rcx,[rax+10]
       mov       edx,[rax+8]
       xor       r8d,r8d
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       mov       r10d,edx
       sub       r10d,20
       js        short M00_L01
M00_L00:
       movsxd    r9,r8d
       vpaddd    ymm0,ymm0,[rcx+r9*4]
       lea       r9d,[r8+8]
       movsxd    r9,r9d
       vpaddd    ymm1,ymm1,[rcx+r9*4]
       lea       r9d,[r8+10]
       movsxd    r9,r9d
       vpaddd    ymm2,ymm2,[rcx+r9*4]
       lea       r9d,[r8+18]
       movsxd    r9,r9d
       vpaddd    ymm3,ymm3,[rcx+r9*4]
       add       r8d,20
       cmp       r10d,r8d
       jge       short M00_L00
M00_L01:
       mov       r10d,edx
       sub       r10d,8
       cmp       r10d,r8d
       jge       short M00_L04
M00_L02:
       vpaddd    ymm0,ymm0,ymm1
       vpaddd    ymm1,ymm2,ymm3
       vpaddd    ymm0,ymm1,ymm0
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddd    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddd    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,4
       vpaddd    xmm0,xmm1,xmm0
       vmovd     ecx,xmm0
       cmp       r8d,edx
       jl        short M00_L05
M00_L03:
       mov       eax,ecx
       vzeroupper
       ret
M00_L04:
       movsxd    r10,r8d
       vpaddd    ymm0,ymm0,[rcx+r10*4]
       add       r8d,8
       mov       r10d,edx
       sub       r10d,8
       cmp       r10d,r8d
       jge       short M00_L04
       jmp       short M00_L02
M00_L05:
       test      r8d,r8d
       jl        short M00_L07
       mov       r10d,[rax+8]
M00_L06:
       mov       r10d,r8d
       add       ecx,[rax+r10*4+10]
       inc       r8d
       cmp       r8d,edx
       jl        short M00_L06
       jmp       short M00_L03
M00_L07:
       mov       r10d,r8d
       add       ecx,[rax+r10*4+10]
       inc       r8d
       cmp       r8d,edx
       jl        short M00_L07
       jmp       short M00_L03
; Total bytes of code 239
```

## .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4 (Job: ShortRun(IterationCount=3, LaunchCount=1, WarmupCount=3))

```assembly
; ZTP_Lab2.Benchmarks.SumBenchmarks.Avx2()
       mov       rax,[rcx+8]
       lea       rcx,[rax+10]
       mov       edx,[rax+8]
       xor       r8d,r8d
       vxorps    ymm0,ymm0,ymm0
       lea       r10d,[rdx-8]
       test      r10d,r10d
       jl        short M00_L01
       nop       dword ptr [rax+rax]
M00_L00:
       movsxd    r9,r8d
       vpaddd    ymm0,ymm0,[rcx+r9*4]
       add       r8d,8
       cmp       r8d,r10d
       jle       short M00_L00
M00_L01:
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddd    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddd    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,4
       vpaddd    xmm0,xmm1,xmm0
       vmovd     ecx,xmm0
       cmp       r8d,edx
       jge       short M00_L03
       test      r8d,r8d
       jl        short M00_L04
M00_L02:
       mov       r10d,r8d
       add       ecx,[rax+r10*4+10]
       inc       r8d
       cmp       r8d,edx
       jl        short M00_L02
M00_L03:
       mov       eax,ecx
       vzeroupper
       ret
M00_L04:
       mov       r10d,r8d
       add       ecx,[rax+r10*4+10]
       inc       r8d
       cmp       r8d,edx
       jl        short M00_L04
       jmp       short M00_L03
; Total bytes of code 136
```

## .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4 (Job: ShortRun(IterationCount=3, LaunchCount=1, WarmupCount=3))

```assembly
; ZTP_Lab2.Benchmarks.SumBenchmarks.Avx512()
       mov       rax,[rcx+8]
       lea       rcx,[rax+10]
       mov       edx,[rax+8]
       xor       r8d,r8d
       vxorps    ymm0,ymm0,ymm0
       lea       r10d,[rdx-10]
       test      r10d,r10d
       jl        short M00_L01
       nop       dword ptr [rax+rax]
M00_L00:
       movsxd    r9,r8d
       vpaddd    zmm0,zmm0,[rcx+r9*4]
       add       r8d,10
       cmp       r8d,r10d
       jle       short M00_L00
M00_L01:
       vmovaps   zmm1,zmm0
       vextracti32x8 ymm0,zmm0,1
       vpaddd    ymm0,ymm0,ymm1
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddd    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddd    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,4
       vpaddd    xmm0,xmm1,xmm0
       vmovd     ecx,xmm0
       cmp       r8d,edx
       jl        short M00_L03
M00_L02:
       mov       eax,ecx
       vzeroupper
       ret
M00_L03:
       test      r8d,r8d
       jl        short M00_L05
       mov       r10d,[rax+8]
M00_L04:
       mov       r10d,r8d
       add       ecx,[rax+r10*4+10]
       inc       r8d
       cmp       r8d,edx
       jl        short M00_L04
       jmp       short M00_L02
M00_L05:
       mov       r10d,r8d
       add       ecx,[rax+r10*4+10]
       inc       r8d
       cmp       r8d,edx
       jl        short M00_L05
       jmp       short M00_L02
; Total bytes of code 160
```

## .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4 (Job: ShortRun(IterationCount=3, LaunchCount=1, WarmupCount=3))

```assembly
; ZTP_Lab2.Benchmarks.SumBenchmarks.Linq()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       lea       rbp,[rsp+40]
       mov       rbx,[rcx+8]
       test      rbx,rbx
       je        near ptr M00_L17
       mov       rcx,offset MT_System.Int32[]
       cmp       [rbx],rcx
       je        near ptr M00_L08
       mov       rcx,offset MT_System.Collections.Generic.List<System.Int32>
       cmp       [rbx],rcx
       je        near ptr M00_L07
       xor       esi,esi
       mov       edi,[rbx+8]
       test      edi,edi
       je        short M00_L01
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       mov       edx,edi
       call      qword ptr [7FFF109BCB58]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
M00_L00:
       jmp       short M00_L05
M00_L01:
       test      byte ptr [7FFF109F4C78],1
       je        near ptr M00_L22
M00_L02:
       mov       rcx,2278D401518
       mov       r14,[rcx]
       jmp       short M00_L00
       xchg      ax,ax
M00_L03:
       mov       [r14+8],ecx
M00_L04:
       mov       ecx,[r14+8]
       mov       eax,[r14+0C]
       cmp       ecx,eax
       jae       near ptr M00_L23
       mov       rax,[r14+10]
       cmp       ecx,[rax+8]
       jae       near ptr M00_L24
       add       esi,[rax+rcx*4+10]
       jo        near ptr M00_L25
M00_L05:
       mov       ecx,[r14+8]
       inc       ecx
       mov       eax,[r14+0C]
       cmp       ecx,eax
       jb        short M00_L03
       mov       [r14+8],eax
       xor       ecx,ecx
       jne       short M00_L04
       mov       eax,esi
M00_L06:
       vzeroupper
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L07:
       mov       eax,[rbx+10]
       mov       rcx,[rbx+8]
       cmp       [rcx+8],eax
       jb        near ptr M00_L18
       add       rcx,10
       jmp       short M00_L09
M00_L08:
       lea       rcx,[rbx+10]
       mov       eax,[rbx+8]
M00_L09:
       cmp       eax,20
       jl        near ptr M00_L19
       mov       eax,eax
       vxorps    ymm0,ymm0,ymm0
       vbroadcastss ymm1,dword ptr [7FFF1060CCE8]
       xor       edx,edx
       lea       r8,[rax-20]
M00_L10:
       vmovups   ymm2,[rcx+rdx*4]
       vpaddd    ymm3,ymm2,ymm0
       vpxor     ymm2,ymm2,ymm3
       vpternlogd ymm0,ymm2,ymm3,48
       vmovups   ymm2,[rcx+rdx*4+20]
       vpaddd    ymm4,ymm2,ymm3
       vpxor     ymm2,ymm2,ymm4
       vpternlogd ymm3,ymm2,ymm4,48
       vpor      ymm0,ymm3,ymm0
       vmovups   ymm2,[rcx+rdx*4+40]
       vpaddd    ymm3,ymm2,ymm4
       vpxor     ymm2,ymm2,ymm3
       vpternlogd ymm4,ymm2,ymm3,48
       vpor      ymm0,ymm4,ymm0
       vmovups   ymm2,[rcx+rdx*4+60]
       vpaddd    ymm4,ymm2,ymm3
       vpxor     ymm2,ymm2,ymm4
       vpternlogd ymm3,ymm2,ymm4,48
       vpternlogd ymm0,ymm3,ymm1,0A8
       vptest    ymm0,ymm0
       jne       short M00_L12
       add       rdx,20
       cmp       rdx,r8
       vmovaps   ymm0,ymm4
       jb        short M00_L10
       lea       r8,[rax-8]
       cmp       rdx,r8
       jae       short M00_L13
       vxorps    ymm2,ymm2,ymm2
M00_L11:
       vmovups   ymm3,[rcx+rdx*4]
       vpaddd    ymm4,ymm0,ymm3
       vpxor     ymm3,ymm4,ymm3
       vpternlogd ymm0,ymm3,ymm4,48
       vpor      ymm2,ymm0,ymm2
       vmovaps   ymm0,ymm4
       add       rdx,8
       cmp       rdx,r8
       jb        short M00_L11
       vptest    ymm1,ymm2
       je        short M00_L13
M00_L12:
       call      qword ptr [7FFF109B6778]
       int       3
M00_L13:
       vmovd     r8d,xmm0
       vmovaps   ymm1,ymm0
       vpextrd   r10d,xmm1,1
       add       r8d,r10d
       jo        near ptr M00_L25
       vmovaps   ymm1,ymm0
       vpextrd   r10d,xmm1,2
       add       r10d,r8d
       jo        near ptr M00_L25
       mov       r8d,r10d
       vmovaps   ymm1,ymm0
       vpextrd   r10d,xmm1,3
       add       r10d,r8d
       jo        near ptr M00_L25
       mov       r8d,r10d
       vextracti128 xmm1,ymm0,1
       vmovd     r10d,xmm1
       add       r10d,r8d
       jo        near ptr M00_L25
       mov       r8d,r10d
       vextracti128 xmm1,ymm0,1
       vpextrd   r10d,xmm1,1
       add       r10d,r8d
       jo        near ptr M00_L25
       mov       r8d,r10d
       vextracti128 xmm1,ymm0,1
       vpextrd   r10d,xmm1,2
       add       r10d,r8d
       jo        near ptr M00_L25
       mov       r8d,r10d
       vextracti128 xmm0,ymm0,1
       vpextrd   r10d,xmm0,3
       add       r10d,r8d
       jo        short M00_L25
       mov       r8d,r10d
       cmp       rdx,rax
       jae       short M00_L15
M00_L14:
       add       r8d,[rcx+rdx*4]
       jo        short M00_L25
       inc       rdx
       cmp       rdx,rax
       jb        short M00_L14
M00_L15:
       mov       ebx,r8d
M00_L16:
       mov       eax,ebx
       jmp       near ptr M00_L06
M00_L17:
       mov       ecx,11
       call      qword ptr [7FFF107B7E58]
       int       3
M00_L18:
       call      qword ptr [7FFF107B7A08]
       int       3
M00_L19:
       xor       edx,edx
       xor       r8d,r8d
       jmp       short M00_L21
M00_L20:
       add       edx,[rcx+r8*4]
       jo        short M00_L25
       inc       r8d
M00_L21:
       cmp       r8d,eax
       jl        short M00_L20
       mov       ebx,edx
       jmp       short M00_L16
M00_L22:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Int32>
       call      qword ptr [7FFF10595728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L02
M00_L23:
       call      qword ptr [7FFF109BCB70]
       int       3
M00_L24:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L25:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 742
```
```assembly
; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       mov       dword ptr [rcx+8],0FFFFFFFF
       mov       [rcx+0C],edx
       ret
; Total bytes of code 11
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M02_L00
       ret
M02_L00:
       jmp       qword ptr [7FFF10595C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rcx,rbx
       call      qword ptr [7FFED1C64D70]; Precode of System.Runtime.CompilerServices.InitHelpers.InitClassSlow(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rbx+20]
       mov       rax,[rax-18]
       mov       [rsp+28],rax
       mov       rax,[rsp+28]
       and       rax,0FFFFFFFFFFFFFFFE
       xor       ecx,ecx
       mov       [rsp+28],rcx
       add       rsp,30
       pop       rbx
       ret
; Total bytes of code 59
```

## .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4 (Job: ShortRun(IterationCount=3, LaunchCount=1, WarmupCount=3))

```assembly
; ZTP_Lab2.Benchmarks.SumBenchmarks.Scalar()
       mov       rax,[rcx+8]
       xor       ecx,ecx
       mov       edx,[rax+8]
       test      edx,edx
       jle       short M00_L01
       add       rax,10
M00_L00:
       add       ecx,[rax]
       add       rax,4
       dec       edx
       jne       short M00_L00
M00_L01:
       mov       eax,ecx
       ret
; Total bytes of code 30
```

## .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4 (Job: ShortRun(IterationCount=3, LaunchCount=1, WarmupCount=3))

```assembly
; ZTP_Lab2.Benchmarks.SumBenchmarks.VectorT()
       mov       rax,[rcx+8]
       lea       rcx,[rax+10]
       mov       edx,[rax+8]
       xor       r8d,r8d
       vxorps    ymm0,ymm0,ymm0
       lea       r10d,[rdx-8]
       test      r10d,r10d
       jl        short M00_L01
       nop       dword ptr [rax+rax]
M00_L00:
       movsxd    r9,r8d
       vpaddd    ymm0,ymm0,[rcx+r9*4]
       add       r8d,8
       cmp       r8d,r10d
       jle       short M00_L00
M00_L01:
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddd    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddd    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,4
       vpaddd    xmm0,xmm1,xmm0
       vmovd     ecx,xmm0
       cmp       r8d,edx
       jge       short M00_L03
       test      r8d,r8d
       jl        short M00_L04
M00_L02:
       mov       r10d,r8d
       add       ecx,[rax+r10*4+10]
       inc       r8d
       cmp       r8d,edx
       jl        short M00_L02
M00_L03:
       mov       eax,ecx
       vzeroupper
       ret
M00_L04:
       mov       r10d,r8d
       add       ecx,[rax+r10*4+10]
       inc       r8d
       cmp       r8d,edx
       jl        short M00_L04
       jmp       short M00_L03
; Total bytes of code 136
```

## .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4 (Job: ShortRun(IterationCount=3, LaunchCount=1, WarmupCount=3))

```assembly
; ZTP_Lab2.Benchmarks.SumBenchmarks.VectorTUnrolled()
       mov       rax,[rcx+8]
       lea       rcx,[rax+10]
       mov       edx,[rax+8]
       xor       r8d,r8d
       vxorps    ymm0,ymm0,ymm0
       vxorps    ymm1,ymm1,ymm1
       vxorps    ymm2,ymm2,ymm2
       vxorps    ymm3,ymm3,ymm3
       mov       r10d,edx
       sub       r10d,20
       js        short M00_L01
M00_L00:
       movsxd    r9,r8d
       vpaddd    ymm0,ymm0,[rcx+r9*4]
       lea       r9d,[r8+8]
       movsxd    r9,r9d
       vpaddd    ymm1,ymm1,[rcx+r9*4]
       lea       r9d,[r8+10]
       movsxd    r9,r9d
       vpaddd    ymm2,ymm2,[rcx+r9*4]
       lea       r9d,[r8+18]
       movsxd    r9,r9d
       vpaddd    ymm3,ymm3,[rcx+r9*4]
       add       r8d,20
       cmp       r10d,r8d
       jge       short M00_L00
M00_L01:
       mov       r10d,edx
       sub       r10d,8
       cmp       r10d,r8d
       jl        short M00_L03
M00_L02:
       movsxd    r9,r8d
       vpaddd    ymm0,ymm0,[rcx+r9*4]
       add       r8d,8
       cmp       r10d,r8d
       jge       short M00_L02
M00_L03:
       vpaddd    ymm0,ymm0,ymm1
       vpaddd    ymm1,ymm2,ymm3
       vpaddd    ymm0,ymm1,ymm0
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddd    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddd    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,4
       vpaddd    xmm0,xmm1,xmm0
       vmovd     ecx,xmm0
       cmp       r8d,edx
       jge       short M00_L05
       test      r8d,r8d
       jl        short M00_L06
       nop       dword ptr [rax+rax]
M00_L04:
       mov       r10d,r8d
       add       ecx,[rax+r10*4+10]
       inc       r8d
       cmp       r8d,edx
       jl        short M00_L04
M00_L05:
       mov       eax,ecx
       vzeroupper
       ret
M00_L06:
       mov       r10d,r8d
       add       ecx,[rax+r10*4+10]
       inc       r8d
       cmp       r8d,edx
       jl        short M00_L06
       jmp       short M00_L05
; Total bytes of code 232
```

## .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4 (Job: ShortRun(IterationCount=3, LaunchCount=1, WarmupCount=3))

```assembly
; ZTP_Lab2.Benchmarks.SumBenchmarks.Avx2()
       mov       rax,[rcx+8]
       lea       rcx,[rax+10]
       mov       edx,[rax+8]
       xor       r8d,r8d
       vxorps    ymm0,ymm0,ymm0
       lea       r10d,[rdx-8]
       test      r10d,r10d
       jl        short M00_L01
       nop       dword ptr [rax+rax]
M00_L00:
       movsxd    r9,r8d
       vpaddd    ymm0,ymm0,[rcx+r9*4]
       add       r8d,8
       cmp       r8d,r10d
       jle       short M00_L00
M00_L01:
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddd    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddd    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,4
       vpaddd    xmm0,xmm1,xmm0
       vmovd     ecx,xmm0
       cmp       r8d,edx
       jge       short M00_L03
       test      r8d,r8d
       jl        short M00_L04
M00_L02:
       mov       r10d,r8d
       add       ecx,[rax+r10*4+10]
       inc       r8d
       cmp       r8d,edx
       jl        short M00_L02
M00_L03:
       mov       eax,ecx
       vzeroupper
       ret
M00_L04:
       mov       r10d,r8d
       add       ecx,[rax+r10*4+10]
       inc       r8d
       cmp       r8d,edx
       jl        short M00_L04
       jmp       short M00_L03
; Total bytes of code 136
```

## .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4 (Job: ShortRun(IterationCount=3, LaunchCount=1, WarmupCount=3))

```assembly
; ZTP_Lab2.Benchmarks.SumBenchmarks.Avx512()
       mov       rax,[rcx+8]
       lea       rcx,[rax+10]
       mov       edx,[rax+8]
       xor       r8d,r8d
       vxorps    ymm0,ymm0,ymm0
       lea       r10d,[rdx-10]
       test      r10d,r10d
       jl        short M00_L01
       nop       dword ptr [rax+rax]
M00_L00:
       movsxd    r9,r8d
       vpaddd    zmm0,zmm0,[rcx+r9*4]
       add       r8d,10
       cmp       r8d,r10d
       jle       short M00_L00
M00_L01:
       vmovaps   zmm1,zmm0
       vextracti32x8 ymm0,zmm0,1
       vpaddd    ymm0,ymm0,ymm1
       vmovaps   ymm1,ymm0
       vextracti128 xmm0,ymm0,1
       vpaddd    xmm0,xmm0,xmm1
       vpsrldq   xmm1,xmm0,8
       vpaddd    xmm0,xmm1,xmm0
       vpsrldq   xmm1,xmm0,4
       vpaddd    xmm0,xmm1,xmm0
       vmovd     ecx,xmm0
       cmp       r8d,edx
       jge       short M00_L03
       test      r8d,r8d
       jl        short M00_L04
       nop       dword ptr [rax]
       nop       dword ptr [rax]
M00_L02:
       mov       r10d,r8d
       add       ecx,[rax+r10*4+10]
       inc       r8d
       cmp       r8d,edx
       jl        short M00_L02
M00_L03:
       mov       eax,ecx
       vzeroupper
       ret
M00_L04:
       mov       r10d,r8d
       add       ecx,[rax+r10*4+10]
       inc       r8d
       cmp       r8d,edx
       jl        short M00_L04
       jmp       short M00_L03
; Total bytes of code 168
```

