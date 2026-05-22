using System;
using System.Collections.Specialized;
using System.Runtime.InteropServices;
using SharpDX;
using SharpDX.D3DCompiler;
using SharpDX.Direct3D11;
using SharpDX.DXGI;
using SharpDX.WPF;
using Buffer = SharpDX.Direct3D11.Buffer;
using SharpDX.Direct3D;
using FlexiWallWPF.Model;
using FlexiWallWPF.ViewModel;
using KinectLib.Event;

namespace FlexiWallWPF.SharpDXFiles
{
    public class Scene : SceneBase<D3D11>
    {
        private readonly FlexiWallViewModel _vm;
        private readonly int _depthImgWidth;
        private readonly int _depthImgHeight;
        private Texture2D _depthTexture;

        public struct SimpleVertex
        {
            public SimpleVertex(Vector3 p, Vector3 t)
            {
                Pos = p;
                Tex = t;
            }
            public Vector3 Pos;
            public Vector3 Tex;

            public const int SizeInBytes = (3 + 3) * 4;

        }

        public struct ConstantBufferData
        {
            public float ShowDepth;
            public float MinDepth;
            public float MaxDepth;
            public float TextureWidth;
            public float TextureHeight;
            public float BlurRadius;
        }


        private Buffer _vertices;
        private Buffer _indices;
        private ShaderBytecode _vertexShaderByteCode;
        private VertexShader _vertexShader;
        private ShaderBytecode _pixelShaderByteCode;
        private PixelShader _pixelShader;
        private InputLayout _layout;

        private readonly Texture2DDescription _descT;

        private ShaderResourceView _textureView;
        private ShaderResourceView _threeDTextureView;
        private SamplerState _gPSamplerLinear;

        private int _numberBytes;

        private ConstantBufferData _data;
        private Buffer _constantBuffer;

        private ViewportF _viewPort;


        public byte[] DepthImage { get; private set; }



        public Scene(FlexiWallViewModel vm)
        {
            _vm = vm;

            if (_vm.KinectVm == null || !_vm.KinectVm.SensorConnected)
                return;

            _data.ShowDepth = 0.0f;
            _data.MinDepth = 0.9f;
            _data.MaxDepth = 1.0f;
            _data.TextureWidth = 1024.0f;
            _data.TextureHeight = 1024.0f;
            _data.BlurRadius = 0.0f;

            _viewPort = new ViewportF(0.0f, 0.0f, 1024.0f, 1024.0f);

            _depthImgWidth = Convert.ToInt32(_vm.KinectVm.Sensor.DepthImgSize.X);
            _depthImgHeight = Convert.ToInt32(_vm.KinectVm.Sensor.DepthImgSize.Y);

            _descT = new Texture2DDescription()
            {
                BindFlags = BindFlags.ShaderResource,
                Usage = ResourceUsage.Default,
                CpuAccessFlags = CpuAccessFlags.None,
                OptionFlags = ResourceOptionFlags.None,
                //Format = SharpDX.DXGI.Format.R8G8B8A8_UNorm,
                Format = Format.B8G8R8A8_UNorm,
                Width = _depthImgWidth,
                Height = _depthImgHeight,
                ArraySize = 1,
                MipLevels = 1,
                SampleDescription = new SampleDescription(1, 0),
            };


            if (vm != null && vm.KinectVm.SensorConnected)
            {
                vm.KinectVm.Sensor.DepthFrameProcessed += UpdateDepthImage;
            }

            if (vm != null && !vm.KinectVm.SensorConnected)
            {
                // Add Event to Calculate Depth from Actions
                vm.Actions.CollectionChanged += UpdateDepthActions;
                
                // On Selected Action
                //vm.SelectedAction.PropertyChanged += UpdateDepthActions
            }

            if (vm != null)
                vm.SelectedTextureChanged += Change3DTexture;

        }

        private void UpdateDepthActions(object sender, NotifyCollectionChangedEventArgs e)
        {
            //DepthImage = e.FrameBytes;
            //numberBytes = e.numberBytes;

            //if (DepthImage != null)
            //{

            //    Texture2D texT = new Texture2D(Renderer.Device, descT);

            //    GCHandle pinnedArray = GCHandle.Alloc(DepthImage, GCHandleType.Pinned);
            //    IntPtr pointer = pinnedArray.AddrOfPinnedObject();

            //    //Update texture with current byte array (unmanaged memory access)
            //    Renderer.Device.ImmediateContext.UpdateSubresource(texT, 0, null, pointer, 640 * 4, 0);

            //    pinnedArray.Free();

            //    textureView = new ShaderResourceView(Renderer.Device, texT);



            //    data.ShowDepth = EffectPropertiesProvider.CurrentlyActiveProperties.ShowDepth ? 1.0f : 0.0f;
            //    data.MinDepth = EffectPropertiesProvider.CurrentlyActiveProperties.ClampDepthMin;
            //    data.MaxDepth = EffectPropertiesProvider.CurrentlyActiveProperties.ClampDepthMax;
            //    data.TextureWidth = 640.0f;
            //    data.TextureHeight = 480.0f;
            //    data.BlurRadius = EffectPropertiesProvider.CurrentlyActiveProperties.BlurRadius;

            //    GCHandle pinnedData = GCHandle.Alloc(data, GCHandleType.Pinned);

            //    //Update constant buffer
            //    DataStream mappedResource;
            //    Renderer.Device.ImmediateContext.MapSubresource(constantBuffer, SharpDX.Direct3D11.MapMode.WriteDiscard, SharpDX.Direct3D11.MapFlags.None, out mappedResource);
            //    mappedResource.Write(data);
            //    Renderer.Device.ImmediateContext.UnmapSubresource(constantBuffer, 0);

            //    pinnedData.Free();

            //}
        }

        private void Change3DTexture(object sender, EventArgs e)
        {
            if (_vm.Use3DTextures && _vm.SelectedDDSTextureResourceViewModel != null)
            {
                var threeDtexture = _vm.SelectedDDSTextureResourceViewModel.Texture;
                // SharpDX.Direct3D11.Resource.FromFile<Texture3D>(device, "Resources/1.dds");

                if (_threeDTextureView != null)
                    _threeDTextureView.Dispose();

                _threeDTextureView = new ShaderResourceView(Renderer.Device, threeDtexture);
            }
        }
        

        private void UpdateDepthImage(object sender, KinectFrameEventArgs e)
        {
            if (!_vm.Use3DTextures)
                return;

            DepthImage = e.FrameBytes;
            _numberBytes = e.numberBytes;

            if (DepthImage != null)
            {

                if (_depthTexture != null)
                    _depthTexture.Dispose();

                _depthTexture = new Texture2D(Renderer.Device, _descT);

                var pinnedArray = GCHandle.Alloc(DepthImage, GCHandleType.Pinned);
                var pointer = pinnedArray.AddrOfPinnedObject();

                //Update texture with current byte array (unmanaged memory access)
                Renderer.Device.ImmediateContext.UpdateSubresource(_depthTexture, 0, null, pointer, _depthImgWidth * 4, 0);

                pinnedArray.Free();

                if (_textureView != null)
                    _textureView.Dispose();

                _textureView = new ShaderResourceView(Renderer.Device, _depthTexture);

                _data.ShowDepth = EffectPropertiesProvider.CurrentlyActiveProperties.ShowDepth ? 1.0f : 0.0f;
                _data.MinDepth = EffectPropertiesProvider.CurrentlyActiveProperties.ClampDepthMin;
                _data.MaxDepth = EffectPropertiesProvider.CurrentlyActiveProperties.ClampDepthMax;
                _data.TextureWidth = _depthImgWidth;
                _data.TextureHeight = _depthImgHeight;
                _data.BlurRadius = EffectPropertiesProvider.CurrentlyActiveProperties.BlurRadius;

                var pinnedData = GCHandle.Alloc(_data, GCHandleType.Pinned);

                //Update constant buffer
                DataStream mappedResource;
                Renderer.Device.ImmediateContext.MapSubresource(_constantBuffer, MapMode.WriteDiscard, SharpDX.Direct3D11.MapFlags.None, out mappedResource);
                mappedResource.Write(_data);
                Renderer.Device.ImmediateContext.UnmapSubresource(_constantBuffer, 0);

                pinnedData.Free();
            }

           
        }

        protected override void Attach()
        {
            if (Renderer == null)
                return;
            var device = Renderer.Device;
            var context = device.ImmediateContext;

            var buffDesc = new BufferDescription()
            {
                SizeInBytes = 32,
                Usage = ResourceUsage.Dynamic,
                BindFlags = BindFlags.ConstantBuffer,
                CpuAccessFlags = CpuAccessFlags.Write,
                OptionFlags = ResourceOptionFlags.None,
                StructureByteStride = 0
            };


            var pinnedData = GCHandle.Alloc(_data, GCHandleType.Pinned);
            var pointerData = pinnedData.AddrOfPinnedObject();

            //Create new constant buffer
            _constantBuffer = new Buffer(device, pointerData, buffDesc);

            pinnedData.Free();

            // Compile Vertex and Pixel shaders
            _vertexShaderByteCode = ShaderBytecode.CompileFromFile("Shader/Source/ShaderTexture.fx", "VS", "vs_4_0");
            _vertexShader = new VertexShader(device, _vertexShaderByteCode);
            _pixelShaderByteCode = ShaderBytecode.CompileFromFile("Shader/Source/ShaderTexture.fx", "PS", "ps_4_0");
            _pixelShader = new PixelShader(device, _pixelShaderByteCode);

            // Layout from VertexShader input signature
            _layout = new InputLayout(device, ShaderSignature.GetInputSignature(_vertexShaderByteCode), new[] { 
                    new InputElement("POSITION", 0, Format.R32G32B32_Float, 0, 0),
                    new InputElement("TEXCOORD", 0, Format.R32G32B32_Float, 12, 0),
                    new InputElement("TEXCOORD", 1, Format.R32G32B32_Float, 24, 0),
            });

            // Write vertex data to a datastream
            var stream = new DataStream(24 * 6, true, true);
            stream.WriteRange(new[]
                                  {
                                      new SimpleVertex(new Vector3(1.0f, 1.0f, 0.0f), new Vector3(1.0f, 1.0f, 0.0f)),
                                      new SimpleVertex(new Vector3(-1.0f, -1.0f, 0.0f), new Vector3(0.0f, 0.0f, 0.0f)),
                                      new SimpleVertex(new Vector3(-1.0f, 1.0f, 0.0f), new Vector3(0.0f, 1.0f, 0.0f)),
                                      new SimpleVertex(new Vector3(1.0f, 1.0f, 0.0f), new Vector3(1.0f, 1.0f, 0.0f)),
                                      new SimpleVertex(new Vector3(1.0f, -1.0f, 0.0f), new Vector3(1.0f, 0.0f, 0.0f)),
                                      new SimpleVertex(new Vector3(-1.0f, -1.0f, 0.0f), new Vector3(0.0f, 0.0f, 0.0f))
                                  });
            stream.Position = 0;

            // Instantiate Vertex buffer from vertex data
            _vertices = new Buffer(device, stream, new BufferDescription()
            {
                BindFlags = BindFlags.VertexBuffer,
                CpuAccessFlags = CpuAccessFlags.None,
                OptionFlags = ResourceOptionFlags.None,
                SizeInBytes = 24 * 6,
                Usage = ResourceUsage.Default,
                StructureByteStride = 0
            });
            stream.Dispose();



            // Load test texture out of byte array

            //Texture2DDescription descT = new Texture2DDescription()
            //{
            //    BindFlags = BindFlags.ShaderResource,
            //    Usage = ResourceUsage.Default,
            //    CpuAccessFlags = CpuAccessFlags.None,
            //    OptionFlags = ResourceOptionFlags.None,
            //    Format = SharpDX.DXGI.Format.R8G8B8A8_UNorm,
            //    Width = 640,
            //    Height = 480,
            //    ArraySize = 1,
            //    MipLevels = 1,
            //    SampleDescription = new SampleDescription(1, 0),
            //};

            //Texture2D texT = new Texture2D(device, descT);


            
            //var textureData = new Byte[640 * 480 * 4];

           
            //for (int i = 0; i < textureData.Length; i=i+4)
            //{

            //    textureData[i] = System.Convert.ToByte(0);
            //    textureData[i+1] = System.Convert.ToByte(0);
            //    textureData[i+2] = System.Convert.ToByte(255);
            //    textureData[i+3] = System.Convert.ToByte(255);

            //}

            //GCHandle pinnedArray = GCHandle.Alloc(textureData, GCHandleType.Pinned);
            //IntPtr pointer = pinnedArray.AddrOfPinnedObject();

            //    //do your stuff
            //    context.UpdateSubresource(texT, 0, null, pointer, 640 * 4, 0);

            //pinnedArray.Free();

            //textureView = new ShaderResourceView(device, texT);



            // Load 3D texture from file
            //Texture3D threeDtexture = SharpDX.Direct3D11.Resource.FromFile<Texture3D>(device, "Resources/DoF/DoF.dds");
            


            // Create Sampler State

            var samplerStateDesc = new SamplerStateDescription()
            {
                Filter = Filter.MinMagMipPoint,
                AddressU = TextureAddressMode.Wrap,
                AddressV = TextureAddressMode.Wrap,
                AddressW = TextureAddressMode.Wrap,
                BorderColor = new Color4(0),
                ComparisonFunction = Comparison.Never,
                MaximumAnisotropy = 0,
                MinimumLod = 0,
                MaximumLod = 0,
                MipLodBias = 0
            };

            _gPSamplerLinear = new SamplerState(device, samplerStateDesc);



            // Prepare All the stages

            context.InputAssembler.InputLayout = (_layout);
            context.InputAssembler.SetVertexBuffers(0, new VertexBufferBinding(_vertices, 24, 0));
            context.InputAssembler.PrimitiveTopology = (PrimitiveTopology.TriangleList);
            context.VertexShader.Set(_vertexShader);
            context.PixelShader.Set(_pixelShader);
            context.PixelShader.SetSampler(0, _gPSamplerLinear);
            context.PixelShader.SetConstantBuffer(0, _constantBuffer);
            
            

        }

        protected override void Detach()
        {
            
            Disposer.SafeDispose(ref _vertexShaderByteCode);
            Disposer.SafeDispose(ref _vertexShader);
            Disposer.SafeDispose(ref _pixelShaderByteCode);
            Disposer.SafeDispose(ref _pixelShader);
            Disposer.SafeDispose(ref _layout);
            Disposer.SafeDispose(ref _textureView);
            Disposer.SafeDispose(ref _threeDTextureView);
            Disposer.SafeDispose(ref _gPSamplerLinear);
            Disposer.SafeDispose(ref _vertices);
            Disposer.SafeDispose(ref _indices);
            Disposer.SafeDispose(ref _constantBuffer);

        }

        public override void RenderScene(DrawEventArgs args)
        {

            Renderer.Device.ImmediateContext.ClearRenderTargetView(Renderer.RenderTargetView, new Color4(0, 0, 0, 1.0f));

            //set correct viewport size for scaling purposes
            var max = Math.Max(Renderer.Device.ImmediateContext.Rasterizer.GetViewports()[0].Width, Renderer.Device.ImmediateContext.Rasterizer.GetViewports()[0].Height);
            Renderer.Device.ImmediateContext.Rasterizer.SetViewport(new ViewportF(0.0f, 0.0f, max, max));

            //draw first six vertices - two triangles
            Renderer.Device.ImmediateContext.Draw(6, 0);
    
            Renderer.Device.ImmediateContext.VertexShader.Set(_vertexShader);
            Renderer.Device.ImmediateContext.PixelShader.Set(_pixelShader);
            Renderer.Device.ImmediateContext.PixelShader.SetShaderResource(0, _threeDTextureView);
            Renderer.Device.ImmediateContext.PixelShader.SetShaderResource(1, _textureView);
            Renderer.Device.ImmediateContext.PixelShader.SetSampler(0, _gPSamplerLinear);
            Renderer.Device.ImmediateContext.PixelShader.SetConstantBuffer(0, _constantBuffer);

            //Console.WriteLine("VP.AspectRatio: " + Renderer.Device.ImmediateContext.Rasterizer.GetViewports()[0].AspectRatio);

        }

    }
}