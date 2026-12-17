using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Stryker.Core.Mutants.CsharpNodeOrchestrators;

internal class AnonymousFunctionExpressionOrchestrator : BaseFunctionOrchestrator<AnonymousFunctionExpressionSyntax>
{
    public override SyntaxNode Mutate(SyntaxNode node, SemanticModel semanticModel, MutationContext context)
    {
        if (IsExpressionTree(node, semanticModel))
        {
            return node;
        }

        return base.Mutate(node, semanticModel, context);
    }

    private static bool IsExpressionTree(SyntaxNode node, SemanticModel semanticModel)
    {
        if (semanticModel == null || node is not LambdaExpressionSyntax)
        {
            return false;
        }

        var convertedType = semanticModel.GetTypeInfo(node).ConvertedType;
        if (convertedType == null)
        {
            return false;
        }

        var original = convertedType.OriginalDefinition;
        return original.Name is "Expression" or "LambdaExpression"
            && original.ContainingNamespace?.ToDisplayString() == "System.Linq.Expressions";
    }

    protected override (BlockSyntax block, ExpressionSyntax expression) GetBodies(AnonymousFunctionExpressionSyntax node) => (node.Block, node.ExpressionBody);

    protected override ParameterListSyntax ParameterList(AnonymousFunctionExpressionSyntax node) => node switch {ParenthesizedLambdaExpressionSyntax parenthesizedLambda => parenthesizedLambda.ParameterList,
        SimpleLambdaExpressionSyntax simpleLambda => SyntaxFactory.ParameterList(SyntaxFactory.SingletonSeparatedList(simpleLambda.Parameter)),
        AnonymousMethodExpressionSyntax anonymousMethod => anonymousMethod.ParameterList,
        _ => throw new ArgumentOutOfRangeException(nameof(node), node, null)
    };

    protected override TypeSyntax ReturnType(AnonymousFunctionExpressionSyntax node) => null;

    protected override AnonymousFunctionExpressionSyntax SwitchToThisBodies(AnonymousFunctionExpressionSyntax node, BlockSyntax blockBody,
        ExpressionSyntax expressionBody) =>
        node.WithBody(blockBody).WithExpressionBody(expressionBody);
}
