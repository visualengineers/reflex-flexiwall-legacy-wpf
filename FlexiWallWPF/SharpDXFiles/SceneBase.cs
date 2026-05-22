using SharpDX.WPF;

namespace FlexiWallWPF.SharpDXFiles
{
    public abstract class SceneBase<T> : IDirect3D
        where T : D3D
    {

        private T _context;

        public virtual T Renderer 
        {
            get { return _context; }
            set
            {
                if (Renderer != null)
                {
                    Renderer.Rendering -= ContextRendering;
                    Detach();
                }
                _context = value;
                if (Renderer != null)
                {
                    Renderer.Rendering += ContextRendering;
                    Attach();
                }
            }
        }

        /// <param name="args"></param>
        public abstract void RenderScene(DrawEventArgs args);


        //public abstract void Dispose();


        protected abstract void Attach();

        /// <summary>
        /// 
        /// </summary>
        protected abstract void Detach();


        /// <param name="args"></param>
        void IDirect3D.Reset(DrawEventArgs args)
        {
            if (Renderer != null)
                Renderer.Reset(args);
        }


        /// <param name="args"></param>
        void IDirect3D.Render(DrawEventArgs args)
        {
            if (Renderer != null)
                Renderer.Render(args);
        }


        /// <param name="aCtx"></param>
        /// <param name="args"></param>
        private void ContextRendering(object aCtx, DrawEventArgs args) { RenderScene(args); }


    }
}
