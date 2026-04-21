using UnityEngine;

namespace SR_MXM
{

    public interface ICulleable
    {
        void setCulled(bool culled);

        bool getCulled();
    }

}
