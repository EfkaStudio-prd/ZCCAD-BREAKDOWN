# decompyle3 version 3.9.3
# Python bytecode version base 3.8.0 (3413)
# Decompiled from: Python 3.8.20 (default, Oct  2 2024, 16:34:12) 
# [Clang 18.1.8 ]
# Embedded file name: F:\Cura410\Build\cura-build-4.10.0\build\inst\lib\python3.8\site-packages\cura\OneAtATimeIterator.py
# Compiled at: 2021-11-02 15:16:25
# Size of source mod 2**32: 6415 bytes
from typing import List
from UM.Scene.Iterator import Iterator as Iterator
from UM.Scene.SceneNode import SceneNode as SceneNode
from functools import cmp_to_key

class OneAtATimeIterator(Iterator.Iterator):
    __doc__ = "Iterator that returns a list of nodes in the order that they need to be printed\n\n    If there is no solution an empty list is returned.\n    Take note that the list of nodes can have children (that may or may not contain mesh data)\n    "

    def __init__(self, scene_node):
        super().__init__(scene_node)
        self._hit_map = [[]]
        self._original_node_list = []

    def _fillStack(self) -> None:
        """Fills the ``_node_stack`` with a list of scene nodes that need to be printed in order. """
        node_list = []
        for node in self._scene_node.getChildren():
            if not issubclass(type(node), SceneNode):
                pass
            elif getattr(node, "_outside_buildarea", False):
                pass
            else:
                if node.callDecoration("getConvexHull"):
                    node_list.append(node)

        if len(node_list) < 2:
            self._node_stack = node_list[:]
            return
        self._original_node_list = node_list[:]
        self._hit_map = [[self._checkHit(i, j) for i in node_list] for j in node_list]
        for a in range(0, len(node_list)):
            for b in range(0, len(node_list)):
                if a != b:
                    if self._hit_map[a][b]:
                        if self._hit_map[b][a]:
                            return None
                    sorted(node_list, key=(cmp_to_key(self._calculateScore)))
                    todo_node_list = [
                     _ObjectOrder([], node_list)]

        while len(todo_node_list) > 0:
            current = todo_node_list.pop()
            for node in current.todo:
                if not self._checkHitMultiple(node, current.order):
                    if not self._checkBlockMultiple(node, current.todo):
                        new_todo_list = current.todo[:]
                        new_todo_list.remove(node)
                        new_order = current.order[:] + [node]
                        if len(new_todo_list) == 0:
                            self._node_stack = new_order
                            return None
                        else:
                            todo_node_list.append(_ObjectOrder(new_order, new_todo_list))

        self._node_stack = []

    def _checkHitMultiple(self, node: SceneNode, other_nodes: List[SceneNode]) -> bool:
        node_index = self._original_node_list.index(node)
        for other_node in other_nodes:
            other_node_index = self._original_node_list.index(other_node)
            if self._hit_map[node_index][other_node_index]:
                return True
            return False

    def _checkBlockMultiple(self, node: SceneNode, other_nodes: List[SceneNode]) -> bool:
        """Check for a node whether it hits any of the other nodes.

        :param node: The node to check whether it collides with the other nodes.
        :param other_nodes: The nodes to check for collisions.
        :return: returns collision between nodes
        """
        node_index = self._original_node_list.index(node)
        for other_node in other_nodes:
            other_node_index = self._original_node_list.index(other_node)
            if not self._hit_map[other_node_index][node_index]:
                if node_index != other_node_index:
                    return True
                return False

    def _calculateScore(self, a: SceneNode, b: SceneNode) -> int:
        """Calculate score simply sums the number of other objects it 'blocks'

        :param a: node
        :param b: node
        :return: sum of the number of other objects
        """
        score_a = sum(self._hit_map[self._original_node_list.index(a)])
        score_b = sum(self._hit_map[self._original_node_list.index(b)])
        return score_a - score_b

    def _checkHit(self, a: SceneNode, b: SceneNode) -> bool:
        """Checks if a can be printed before b

        :param a: node
        :param b: node
        :return: true if a can be printed before b
        """
        if a == b:
            return False
        a_hit_hull = a.callDecoration("getConvexHullBoundary")
        b_hit_hull = b.callDecoration("getConvexHullHeadFull")
        overlap = a_hit_hull.intersectsPolygon(b_hit_hull)
        if overlap:
            return True
        a_hit_hull = a.callDecoration("getAdhesionArea")
        b_hit_hull = b.callDecoration("getAdhesionArea")
        overlap = a_hit_hull.intersectsPolygon(b_hit_hull)
        if overlap:
            return True
        return False

class _ObjectOrder:
    __doc__ = "Internal object used to keep track of a possible order in which to print objects."

    def __init__(self, order: List[SceneNode], todo: List[SceneNode]) -> None:
        """Creates the _ObjectOrder instance.

        :param order: List of indices in which to print objects, ordered by printing order.
        :param todo: List of indices which are not yet inserted into the order list.
        """
        self.order = order
        self.todo = todo

# okay decompiling cura_pyc/cura/OneAtATimeIterator.pyc
