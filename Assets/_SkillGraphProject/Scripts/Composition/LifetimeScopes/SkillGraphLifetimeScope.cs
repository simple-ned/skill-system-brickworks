using System;
using SkillGraphProject.Data.Progression;
using SkillGraphProject.Data.Skills;
using SkillGraphProject.Domain.Skills;
using SkillGraphProject.Presentation.Skills;
using SkillGraphProject.Views.Skills;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace SkillGraphProject.Composition.LifetimeScopes
{
    public class SkillGraphLifetimeScope : LifetimeScope
    {
        [SerializeField] private SkillSystemConfigSO skillSystemConfig;
        
        protected override void Configure(IContainerBuilder builder)
        {
            RegisterPresentationLayer(builder);
            RegisterDomainLayer(builder);
            RegisterDataLayer(builder);

            // Resolving (чтобы инстансы создались, достаточно зарезолвить SkillGraphPresenter)
            builder.RegisterBuildCallback(container => { 
                container.Resolve<SkillScreenPresenter>();
            });
        }

        private void RegisterDataLayer(IContainerBuilder builder)
        {
            builder.Register<PlayerProgressionData>(Lifetime.Singleton);
            builder.RegisterInstance(skillSystemConfig);
        }

        private void RegisterDomainLayer(IContainerBuilder builder)
        {
            builder.Register<SkillGraph>(Lifetime.Scoped);
            builder.Register<SkillService>(Lifetime.Scoped)
                .As<ISkillScreenModel>().
                AsSelf();
        }

        private void RegisterPresentationLayer(IContainerBuilder builder)
        {
            builder.RegisterComponentInHierarchy<SkillsScreenView>()
                .As<ISkillsScreenView>();
            builder.Register<SkillScreenPresenter>(Lifetime.Scoped)
                .As<IDisposable>()
                .AsSelf();
        }
    }
}