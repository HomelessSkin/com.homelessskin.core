using System;

using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

using UnityEngine;

using static Unity.Entities.SystemAPI;

namespace Core
{
    [UpdateInGroup(typeof(SpawnSystemGroup), OrderFirst = true)]
    public partial struct SpawnSystem : ISystem
    {
        NativeHashMap<long, bool> Map;

        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<Source>();
            state.RequireForUpdate<SpawnRequest>();

            Map = new NativeHashMap<long, bool>(1, Allocator.Persistent);
        }
        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var ecb = Sys.ECB(state.WorldUpdateAllocator);
            var prefabs = GetSingletonBuffer<Core.Source>();

            Map.Clear();
            foreach (var spawn in Query<Spawn>())
                Map[spawn.OperationID] = true;

            foreach (var (request, entity) in Query<SpawnRequest>().WithEntityAccess())
            {
                if (Map.ContainsKey(request.OperationID))
                    continue;

                Map[request.OperationID] = true;

                var instance = Sys.InstantiateAt(Sys.GetBufferElement(request.PrefabID, prefabs).Value,
                       LocalTransform.FromPositionRotation(request.Position, request.Rotation), ref ecb);

                ecb.AddComponent(instance, new Spawn { OperationID = request.OperationID });
                ecb.DestroyEntity(entity);
            }

            ecb.Playback(state.EntityManager);
        }
        [BurstCompile]
        public void OnDestroy(ref SystemState state)
        {
            if (Map.IsCreated)
                Map.Dispose();
        }
    }

    [Serializable]
    public struct SpawnRequest : IComponentData
    {
        public long OperationID;
        public int PrefabID;
        public float3 Position;
        public quaternion Rotation;

        public SpawnRequest(int prefabID, int uniqueID)
        {
            OperationID = uniqueID;
            PrefabID = prefabID;

            Position = 0f;
            Rotation = quaternion.identity;
        }
        public SpawnRequest(int prefabID, int uniqueID, float3 position, quaternion rotation)
        {
            OperationID = uniqueID + position.GetHashCode() + rotation.GetHashCode();
            PrefabID = prefabID;

            Position = position;
            Rotation = rotation;
        }
        public SpawnRequest(int prefabID, int uniqueID, LocalTransform transform)
        {
            OperationID = uniqueID + transform.Position.GetHashCode() + transform.Rotation.GetHashCode();
            PrefabID = prefabID;

            Position = transform.Position;
            Rotation = transform.Rotation;
        }
        public SpawnRequest(int prefabID, int uniqueID, LocalTransform transform, float3 offset)
        {
            OperationID = uniqueID + (transform.Position + offset).GetHashCode() + transform.Rotation.GetHashCode();
            PrefabID = prefabID;

            Position = transform.Position + offset;
            Rotation = transform.Rotation;
        }
        public SpawnRequest(int prefabID, int uniqueID, Transform transform)
        {
            OperationID = uniqueID + transform.position.GetHashCode() + transform.rotation.GetHashCode();
            PrefabID = prefabID;

            Position = transform.position;
            Rotation = transform.rotation;
        }
        public SpawnRequest(int prefabID, int uniqueID, Transform transform, Vector3 offset)
        {
            OperationID = uniqueID + (transform.position + offset).GetHashCode() + transform.rotation.GetHashCode();
            PrefabID = prefabID;

            Position = transform.position + offset;
            Rotation = transform.rotation;
        }
    }

    public struct PlayerTag : IComponentData { }
    public struct Spawn : IComponentData
    {
        public long OperationID;
    }
}