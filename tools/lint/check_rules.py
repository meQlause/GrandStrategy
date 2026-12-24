"""Enforces the CODING_STANDARDS.md limits Roslyn analyzers cannot express.
Usage: python check_rules.py <repo_root>   -> exit 1 on any violation."""
import xml.etree.ElementTree as xml
import re
import sys
from collections import Counter
from pathlib import Path

import tree_sitter_c_sharp
from tree_sitter import Language, Parser

MAX_FUNC_LINES, MAX_FILE_LINES, MAX_PARAMS, MAX_COMPLEXITY, MAX_NESTING, MIN_NAME = 30, 200, 4, 10, 3, 3
SHORT_NAMES = {"id", "hp", "xp", "ui", "_"}
CODE_DIRS = ("src", "tests")
SKIP_PARTS = {"bin", "obj"}
ALLOWED_REFS = {
    "Core": set(), "Land": set(), "Shapes": set(), "Research": {"Core"}, "Economy": {"Core"}, "Trade": {"Economy", "Core"}, "War": {"Economy", "Core"},
    "Society": {"Economy", "Core"}, "Actors": {"Core"}, "Events": {"Core"}, "Data": {"Core", "Research", "Events"},
    "Sim": {"Core", "Economy", "Trade", "Society", "Actors", "War", "Events", "Data", "Research"}, "Console": {"Sim"},
}
JSON_PACKAGES = {"Newtonsoft.Json"}
JSON_READERS = {"Data", "Shapes"}
FUNCS = {"method_declaration", "constructor_declaration", "local_function_statement", "accessor_declaration",
         "lambda_expression", "operator_declaration", "destructor_declaration"}
BRANCHES = {"if_statement", "while_statement", "for_statement", "foreach_statement", "do_statement",
            "switch_section", "catch_clause", "conditional_expression", "switch_expression_arm"}
NESTERS = {"if_statement", "while_statement", "for_statement", "foreach_statement", "do_statement",
           "switch_statement", "try_statement", "using_statement", "lock_statement"}
DECLS = {"class_declaration", "struct_declaration", "interface_declaration", "enum_declaration",
         "record_declaration", "method_declaration", "property_declaration", "event_declaration",
         "delegate_declaration"}
NAMED = DECLS | {"enum_member_declaration", "variable_declarator", "parameter", "local_function_statement", "declaration_pattern",
                 "catch_declaration", "type_parameter", "single_variable_designation"}
TYPES = {"class_declaration", "struct_declaration", "interface_declaration", "enum_declaration",
         "record_declaration"}
ENTRY_NAME = re.compile(r"^Main$")
LOGIC = {"&&", "||", "??"}

PARSER = Parser(Language(tree_sitter_c_sharp.language()))


def walk(node):
    yield node
    for child in node.children:
        yield from walk(child)


def decl_name(node):
    name = node.child_by_field_name("name") or node.child_by_field_name("left")
    if name is None and node.type in ("single_variable_designation", "type_parameter"):
        name = node.child(0)
    if name is None and node.type == "variable_declarator":
        name = next((c for c in node.children if c.type == "identifier"), None)
    return name if name is not None and name.type == "identifier" else None


def line_span(node):
    return node.end_point[0] - node.start_point[0] + 1


def depth(node, level=0):
    inner = level + 1 if node.type in NESTERS else level
    return max([inner] + [depth(child, inner) for child in node.children if child.type not in FUNCS])


def complexity(node):
    count = 1
    for sub in walk(node):
        if sub.type in BRANCHES:
            count += 1
        elif sub.type == "binary_expression" and getattr(sub.child_by_field_name("operator"), "type", "") in LOGIC:
            count += 1
    return count


def check_function(node, report):
    body = node.child_by_field_name("body") or next((c for c in node.children if c.type == "block"), None)
    label = (decl_name(node).text.decode() if decl_name(node) else node.type) + "()"
    if body is not None and line_span(body) - 2 > MAX_FUNC_LINES:
        report(node, f"{label} body has {line_span(body) - 2} lines (max {MAX_FUNC_LINES})")
    params = node.child_by_field_name("parameters")
    if params is not None and params.named_child_count > MAX_PARAMS:
        report(node, f"{label} has {params.named_child_count} parameters (max {MAX_PARAMS})")
    if node.type != "lambda_expression":
        if complexity(node) > MAX_COMPLEXITY:
            report(node, f"{label} cyclomatic complexity {complexity(node)} (max {MAX_COMPLEXITY})")
        if body is not None and depth(body) > MAX_NESTING:
            report(node, f"{label} nesting depth {depth(body)} (max {MAX_NESTING})")


def check_file(path, tree, source, report):
    lines = source.count(b"\n") + 1
    if lines > MAX_FILE_LINES:
        report(tree.root_node, f"file has {lines} lines (max {MAX_FILE_LINES})")
    if re.search(rb"^\s*#\s*(region|endregion)", source, re.M):
        report(tree.root_node, "#region is not allowed")
    for node in walk(tree.root_node):
        if node.type == "comment":
            report(node, "comments are not allowed")
        if node.type in FUNCS:
            check_function(node, report)
        if node.type in NAMED and node.type != "lambda_expression":
            name = decl_name(node)
            if name is not None and len(name.text) < MIN_NAME and name.text.decode() not in SHORT_NAMES:
                report(name, f"name '{name.text.decode()}' is shorter than {MIN_NAME} characters")
        if node.type == "lambda_expression":
            params = node.child_by_field_name("parameters")
            if params is not None and params.type == "identifier" and len(params.text) < MIN_NAME:
                report(params, f"lambda parameter '{params.text.decode()}' is shorter than {MIN_NAME} characters")


def is_entry_point(node):
    if any(child.type == "attribute_list" for child in node.children):
        return True
    modifiers = {child.text.decode() for child in node.children if child.type == "modifier"}
    name = decl_name(node).text.decode()
    return "override" in modifiers or bool(ENTRY_NAME.match(name))


def check_dead_code(parsed, report_at):
    usage = Counter()
    for _, tree, _ in parsed:
        usage.update(n.text.decode() for n in walk(tree.root_node) if n.type == "identifier")
    for path, tree, _ in parsed:
        for node in walk(tree.root_node):
            if node.type not in DECLS or decl_name(node) is None or is_entry_point(node):
                continue
            name = decl_name(node).text.decode()
            if usage[name] <= 1:
                report_at(path, node, f"'{name}' is never used (dead code)")


def find_cycle(graph):
    state = {}

    def visit(name, trail):
        if state.get(name) == 1:
            return trail[trail.index(name):] + [name]
        if state.get(name) == 2:
            return None
        state[name] = 1
        for nxt in sorted(graph.get(name, ())):
            found = visit(nxt, trail + [name])
            if found:
                return found
        state[name] = 2
        return None

    return next((c for c in map(lambda n: visit(n, []), sorted(graph)) if c), None)


def allowed_for(stem):
    if stem in ALLOWED_REFS:
        return ALLOWED_REFS[stem]
    return {stem[: -len(".Tests")]} if stem.endswith(".Tests") else None


def check_projects(root, problems):
    graph = {}
    for csproj in sorted(p for d in CODE_DIRS for p in (root / d).rglob("*.csproj") if not SKIP_PARTS & set(p.parts)):
        stem, rel = csproj.stem, csproj.relative_to(root)
        refs = {Path(r.get("Include").replace("\\", "/")).stem for r in xml.parse(csproj).iter("ProjectReference")}
        graph[stem] = refs
        allowed = allowed_for(stem)
        if allowed is None:
            problems.append(f"{rel}:1: unknown module '{stem}'")
            continue
        for extra in sorted(refs - allowed):
            problems.append(f"{rel}:1: '{stem}' may not reference '{extra}'")
        for pkg in xml.parse(csproj).iter("PackageReference"):
            if pkg.get("Include") in JSON_PACKAGES and stem not in JSON_READERS:
                problems.append(f"{rel}:1: package '{pkg.get('Include')}' is allowed only in {', '.join(sorted(JSON_READERS))}")
    cycle = find_cycle(graph)
    if cycle:
        problems.append("project reference cycle: " + " -> ".join(cycle))


def main():
    project = Path(sys.argv[1] if len(sys.argv) > 1 else ".").resolve()
    files = [p for d in CODE_DIRS for p in sorted((project / d).rglob("*.cs")) if not SKIP_PARTS & set(p.parts)]
    parsed = [(p, PARSER.parse(p.read_bytes()), p.read_bytes()) for p in files]
    problems = []

    def report_at(path, node, message):
        problems.append(f"{path.relative_to(project)}:{node.start_point[0] + 1}: {message}")

    for path, tree, source in parsed:
        check_file(path, tree, source, lambda node, message, path=path: report_at(path, node, message))
    check_dead_code(parsed, report_at)
    check_projects(project, problems)
    print("\n".join(problems) or f"check_rules: {len(files)} files OK")
    return 1 if problems else 0


if __name__ == "__main__":
    sys.exit(main())
