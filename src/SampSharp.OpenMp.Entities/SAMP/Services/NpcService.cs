using System.Numerics;
using SampSharp.OpenMp.Core.Std;
using INPCComponent = SampSharp.OpenMp.Core.Api.INPCComponent;

namespace SampSharp.Entities.SAMP;

internal sealed class NpcService(SampSharpEnvironment environment) : INpcService
{
    private readonly SafeComponentHandle<INPCComponent> _npcs = environment.SafeComponentHandleProvider.Get<INPCComponent>();

    private INPCComponent Npcs => _npcs;

    public int CreatePath()
    {
        unsafe
        {
            return Npcs.CreatePath();
        }
    }

    public bool DestroyPath(int pathId)
    {
        unsafe
        {
            return Npcs.DestroyPath(pathId);
        }
    }

    public void DestroyAllPaths()
    {
        unsafe
        {
            Npcs.DestroyAllPaths();
        }
    }

    public Size GetPathCount()
    {
        unsafe
        {
            return Npcs.GetPathCount();
        }
    }

    public bool AddPointToPath(int pathId, Vector3 position, float stopRange)
    {
        unsafe
        {
            return Npcs.AddPointToPath(pathId, position, stopRange);
        }
    }

    public bool RemovePointFromPath(int pathId, Size pointIndex)
    {
        unsafe
        {
            return Npcs.RemovePointFromPath(pathId, pointIndex);
        }
    }

    public bool ClearPath(int pathId)
    {
        unsafe
        {
            return Npcs.ClearPath(pathId);
        }
    }

    public Size GetPathPointCount(int pathId)
    {
        unsafe
        {
            return Npcs.GetPathPointCount(pathId);
        }
    }

    public bool GetPathPoint(int pathId, Size pointIndex, out Vector3 position, out float stopRange)
    {
        unsafe
        {
            return Npcs.GetPathPoint(pathId, pointIndex, out position, out stopRange);
        }
    }

    public bool HasPathPointInRange(int pathId, Vector3 position, float radius)
    {
        unsafe
        {
            return Npcs.HasPathPointInRange(pathId, position, radius);
        }
    }

    public bool IsValidPath(int pathId)
    {
        unsafe
        {
            return Npcs.IsValidPath(pathId);
        }
    }

    public int LoadRecord(string filePath)
    {
        ArgumentNullException.ThrowIfNull(filePath);
        unsafe
        {
            return Npcs.LoadRecord(filePath);
        }
    }

    public bool UnloadRecord(int recordId)
    {
        unsafe
        {
            return Npcs.UnloadRecord(recordId);
        }
    }

    public bool IsValidRecord(int recordId)
    {
        unsafe
        {
            return Npcs.IsValidRecord(recordId);
        }
    }

    public Size GetRecordCount()
    {
        unsafe
        {
            return Npcs.GetRecordCount();
        }
    }

    public void UnloadAllRecords()
    {
        unsafe
        {
            Npcs.UnloadAllRecords();
        }
    }

    public bool OpenNode(int nodeId)
    {
        unsafe
        {
            return Npcs.OpenNode(nodeId);
        }
    }

    public void CloseNode(int nodeId)
    {
        unsafe
        {
            Npcs.CloseNode(nodeId);
        }
    }

    public bool IsNodeOpen(int nodeId)
    {
        unsafe
        {
            return Npcs.IsNodeOpen(nodeId);
        }
    }

    public byte GetNodeType(int nodeId)
    {
        unsafe
        {
            return Npcs.GetNodeType(nodeId);
        }
    }

    public bool SetNodePoint(int nodeId, ushort pointId)
    {
        unsafe
        {
            return Npcs.SetNodePoint(nodeId, pointId);
        }
    }

    public bool GetNodePointPosition(int nodeId, out Vector3 position)
    {
        unsafe
        {
            return Npcs.GetNodePointPosition(nodeId, out position);
        }
    }

    public int GetNodePointCount(int nodeId)
    {
        unsafe
        {
            return Npcs.GetNodePointCount(nodeId);
        }
    }

    public bool GetNodeInfo(int nodeId, out uint vehicleNodes, out uint pedNodes, out uint naviNodes)
    {
        unsafe
        {
            return Npcs.GetNodeInfo(nodeId, out vehicleNodes, out pedNodes, out naviNodes);
        }
    }
}
